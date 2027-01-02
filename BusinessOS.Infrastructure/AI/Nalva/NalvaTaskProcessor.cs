using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Nalva;
using BusinessOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BusinessOS.Infrastructure.AI.Nalva;

/// <summary>
/// Polls the durable tenant task queue and recovers tasks abandoned by a terminated worker.
/// </summary>
public sealed class NalvaTaskProcessor : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan StaleTaskThreshold = TimeSpan.FromMinutes(10);
    private const int RecoveryBatchSize = 100;

    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<NalvaTaskProcessor> _logger;

    public NalvaTaskProcessor(IServiceScopeFactory scopes, ILogger<NalvaTaskProcessor> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Nalva task processor pass failed.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task ProcessOnceAsync(CancellationToken cancellationToken)
    {
        using var lookup = _scopes.CreateScope();
        var db = lookup.ServiceProvider.GetRequiredService<BusinessOSDbContext>();
        var now = DateTime.UtcNow;

        await RecoverStaleTasksAsync(db, now, cancellationToken);

        var due = await db.NalvaTasks.IgnoreQueryFilters()
            .Where(x => !x.IsDeleted
                && x.Status == NalvaStatuses.Queued
                && x.RunAfter <= now
                && (x.NextAttemptAt == null || x.NextAttemptAt <= now))
            .OrderByDescending(x => x.Priority)
            .ThenBy(x => x.Deadline ?? DateTime.MaxValue)
            .ThenBy(x => x.RunAfter)
            .Select(x => new { x.Id, x.TenantId })
            .Take(40)
            .ToListAsync(cancellationToken);

        var selected = due
            .GroupBy(x => x.TenantId)
            .SelectMany(group => group.Take(NalvaLimits.TasksPerCompanyPerPass))
            .Take(NalvaLimits.TasksPerPass)
            .ToList();

        foreach (var item in selected)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var job = _scopes.CreateScope();
            var tenant = job.ServiceProvider.GetRequiredService<ITenantProvider>();
            tenant.SetTenantId(item.TenantId);

            var tenantDb = job.ServiceProvider.GetRequiredService<BusinessOSDbContext>();
            var claimedAt = DateTime.UtcNow;
            await tenantDb.NalvaTasks
                .Where(x => x.Id == item.Id && x.Status == NalvaStatuses.Queued)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.UpdatedAt, claimedAt),
                    cancellationToken);

            var engine = job.ServiceProvider.GetRequiredService<INalvaExecutionEngine>();
            await engine.RunQueuedTaskAsync(item.Id, cancellationToken);
        }
    }

    private async Task RecoverStaleTasksAsync(
        BusinessOSDbContext db,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var staleBefore = now - StaleTaskThreshold;
        var staleTasks = await db.NalvaTasks.IgnoreQueryFilters()
            .Where(x => !x.IsDeleted
                && x.Status == NalvaStatuses.Running
                && (x.UpdatedAt ?? x.CreatedAt) <= staleBefore)
            .OrderBy(x => x.UpdatedAt ?? x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.TenantId,
                x.Attempt,
                x.MaxAttempts
            })
            .Take(RecoveryBatchSize)
            .ToListAsync(cancellationToken);

        foreach (var staleTask in staleTasks)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var execution = await db.NalvaExecutions.IgnoreQueryFilters()
                .Where(x => !x.IsDeleted && x.TenantId == staleTask.TenantId && x.TaskId == staleTask.Id)
                .OrderByDescending(x => x.StartedAt)
                .Select(x => new { x.Id, x.Status, x.StartedAt })
                .FirstOrDefaultAsync(cancellationToken);

            var decision = NalvaTaskRecoveryPolicy.Decide(
                execution?.Status,
                staleTask.Attempt,
                staleTask.MaxAttempts);

            var recoveredAt = DateTime.UtcNow;
            var error = decision.Message;

            var updated = await db.NalvaTasks.IgnoreQueryFilters()
                .Where(x => x.Id == staleTask.Id
                    && x.TenantId == staleTask.TenantId
                    && x.Status == NalvaStatuses.Running
                    && (x.UpdatedAt ?? x.CreatedAt) <= staleBefore)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Status, decision.Status)
                        .SetProperty(x => x.Attempt, x => decision.IncrementAttempt ? x.Attempt + 1 : x.Attempt)
                        .SetProperty(x => x.ClaimToken, (Guid?)null)
                        .SetProperty(x => x.NextAttemptAt, (DateTime?)(decision.Status == NalvaStatuses.Queued ? recoveredAt : null))
                        .SetProperty(x => x.CompletedExecutionId, (Guid?)execution?.Id)
                        .SetProperty(x => x.LastError, error)
                        .SetProperty(x => x.ErrorClass, decision.ErrorClass)
                        .SetProperty(x => x.UpdatedAt, recoveredAt),
                    cancellationToken);

            if (updated == 0)
                continue;

            if (decision.MarkExecutionInterrupted && execution is not null)
            {
                await db.NalvaExecutions.IgnoreQueryFilters()
                    .Where(x => x.Id == execution.Id
                        && x.TenantId == staleTask.TenantId
                        && x.Status == NalvaStatuses.Running)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(x => x.Status, NalvaStatuses.Failed)
                            .SetProperty(x => x.Error, error)
                            .SetProperty(x => x.CompletedAt, recoveredAt)
                            .SetProperty(x => x.DurationMs, (int)Math.Max(0, (recoveredAt - execution.StartedAt).TotalMilliseconds))
                            .SetProperty(x => x.UpdatedAt, recoveredAt),
                        cancellationToken);
            }

            _logger.LogWarning(
                "Recovered stale Nalva task {TaskId} for tenant {TenantId}. NewStatus={Status}, ExecutionId={ExecutionId}",
                staleTask.Id,
                staleTask.TenantId,
                decision.Status,
                execution?.Id);
        }
    }
}
