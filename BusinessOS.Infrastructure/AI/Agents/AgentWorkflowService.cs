using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Agents.DTOs;
using BusinessOS.Application.Features.Agents.Services;
using BusinessOS.Domain.Entities;
using BusinessOS.Domain.Enums;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessOS.Infrastructure.AI.Agents;

public sealed class AgentWorkflowService : IAgentWorkflowService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AgentWorkflowService> _logger;

    public AgentWorkflowService(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        ILogger<AgentWorkflowService> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _logger = logger;
    }


    private static readonly JsonSerializerOptions CheckpointJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InitializeCheckpointAsync(Guid workflowId, AgentWorkflowCheckpointDto checkpoint, CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        if (run.ProgressJson is not null)
            throw new InvalidOperationException("A workflow checkpoint has already been initialized.");
        run.ProgressJson = JsonSerializer.Serialize(checkpoint, CheckpointJsonOptions);
        run.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateCheckpointAsync(Guid workflowId, AgentWorkflowCheckpointDto checkpoint, CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.ProgressJson = JsonSerializer.Serialize(checkpoint with { UpdatedAt = DateTime.UtcNow }, CheckpointJsonOptions);
        run.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<AgentWorkflowRecoveryDto?> ReconcileInterruptedStepAsync(
        Guid workflowId,
        AgentWorkflowReconciliationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.Roles.Any(role =>
                string.Equals(role, "Owner", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)))
            throw new UnauthorizedAccessException("Only a tenant owner or admin can reconcile an interrupted workflow.");

        if (string.IsNullOrWhiteSpace(request.StepKey) || string.IsNullOrWhiteSpace(request.OperatorNote))
            throw new ArgumentException("A step key and operator note are required.", nameof(request));

        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        if (!string.Equals(run.UserId, _currentUser.UserId, StringComparison.Ordinal))
            throw new InvalidOperationException($"Workflow '{workflowId}' was not found.");

        AgentWorkflowCheckpointDto? checkpoint;
        try
        {
            checkpoint = string.IsNullOrWhiteSpace(run.ProgressJson)
                ? null
                : JsonSerializer.Deserialize<AgentWorkflowCheckpointDto>(run.ProgressJson, CheckpointJsonOptions);
        }
        catch (JsonException)
        {
            checkpoint = null;
        }

        if (checkpoint is null
            || checkpoint.State is not ("Executing" or "ReconciliationRequired")
            || !string.Equals(checkpoint.CurrentStepKey, request.StepKey, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The workflow has no matching interrupted step that requires reconciliation.");

        var step = FindStep(run, request.StepKey);
        if (step.Status is not (AgentWorkflowStepStatus.Running or AgentWorkflowStepStatus.Failed))
            throw new InvalidOperationException("Only a running or failed interrupted step can be reconciled.");

        var now = DateTime.UtcNow;
        var note = AuditFields.SafeError(request.OperatorNote);
        var reconciliation = new AgentWorkflowReconciliationDto
        {
            StepKey = step.StepKey,
            SideEffectApplied = request.SideEffectApplied,
            OperatorNote = note,
            OperatorUserId = _currentUser.UserId ?? string.Empty,
            ReconciledAtUtc = now
        };

        if (request.SideEffectApplied)
        {
            step.Status = AgentWorkflowStepStatus.Completed;
            step.CompletedAt = now;
            step.Message = $"Operator verified the action was applied: {note}";
        }
        else
        {
            // Reset only after an operator explicitly verifies that no side effect occurred.
            step.Status = AgentWorkflowStepStatus.Pending;
            step.StartedAt = null;
            step.CompletedAt = null;
            step.Message = $"Operator verified no side effect occurred; eligible for a later controlled retry: {note}";
        }

        run.Status = AgentWorkflowStatus.Pending;
        run.CompletedAt = null;
        run.ErrorMessage = null;
        run.ResultSummary = null;
        run.CurrentStepIndex = step.SortOrder;
        run.ProgressJson = JsonSerializer.Serialize(checkpoint with
        {
            State = "Ready",
            CurrentStepKey = null,
            Reconciliation = reconciliation,
            UpdatedAt = now
        }, CheckpointJsonOptions);
        run.UpdatedAt = now;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogWarning(
            "Operator {UserId} reconciled workflow {WorkflowId} step {StepKey}; side effect applied: {Applied}",
            _currentUser.UserId,
            workflowId,
            step.StepKey,
            request.SideEffectApplied);

        return await GetRecoveryStatusAsync(workflowId, cancellationToken);
    }

    public async Task<AgentWorkflowRecoveryDto?> GetRecoveryStatusAsync(Guid workflowId, CancellationToken cancellationToken = default)
    {
        var tenantId = RequireTenantId();
        var run = await _context.AgentWorkflowRuns.AsNoTracking().Include(item => item.Steps)
            .FirstOrDefaultAsync(item => item.TenantId == tenantId && item.UserId == _currentUser.UserId && item.Id == workflowId, cancellationToken);
        if (run is null) return null;

        AgentWorkflowCheckpointDto? checkpoint = null;
        if (!string.IsNullOrWhiteSpace(run.ProgressJson))
        {
            try
            {
                using var document = JsonDocument.Parse(run.ProgressJson);
                if (document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("version", out _))
                    checkpoint = JsonSerializer.Deserialize<AgentWorkflowCheckpointDto>(run.ProgressJson, CheckpointJsonOptions);
            }
            catch (JsonException) { /* Legacy progress payloads are not resumable checkpoints. */ }
        }

        var runningStep = run.Steps.FirstOrDefault(step => step.Status == AgentWorkflowStepStatus.Running);
        var completed = run.Steps.Where(step => step.Status is AgentWorkflowStepStatus.Completed or AgentWorkflowStepStatus.Skipped)
            .OrderBy(step => step.SortOrder).Select(step => step.StepKey).ToList();
        var pending = run.Steps.Where(step => step.Status == AgentWorkflowStepStatus.Pending)
            .OrderBy(step => step.SortOrder).Select(step => step.StepKey).ToList();
        var reconciliation = runningStep is not null || checkpoint?.State is "Executing" or "ReconciliationRequired";
        return new AgentWorkflowRecoveryDto
        {
            WorkflowId = run.Id,
            CheckpointVersion = checkpoint?.Version,
            RecoveryState = checkpoint is null ? "LegacyCheckpointUnavailable" : reconciliation ? "ReconciliationRequired" : checkpoint.State,
            CanResume = false,
            RequiresReconciliation = reconciliation,
            CurrentStepKey = runningStep?.StepKey ?? checkpoint?.CurrentStepKey,
            CheckpointUpdatedAt = checkpoint?.UpdatedAt,
            CompletedSteps = completed,
            PendingSteps = pending,
            Guidance = reconciliation
                ? "The in-flight step may have reached an external system. Verify its outcome before any retry."
                : checkpoint is null
                    ? "This workflow predates versioned checkpoints or has an unreadable checkpoint; automatic recovery is unavailable."
                    : checkpoint.Reconciliation is not null
                        ? "An operator verified the interrupted step outcome. Controlled workflow resume is not enabled yet."
                        : "A compatible checkpoint is available. Automatic resume is not enabled in this recovery slice.",
            LastReconciliation = checkpoint?.Reconciliation
        };
    }

    public async Task<AgentWorkflowStepDto> CompleteStepWithCheckpointAsync(Guid workflowId, string stepKey, string? message, AgentWorkflowCheckpointDto checkpoint, CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var step = FindStep(run, stepKey);
        if (step.Status != AgentWorkflowStepStatus.Running)
            throw new InvalidOperationException($"Step '{stepKey}' is not in the running state.");
        var now = DateTime.UtcNow;
        step.Status = AgentWorkflowStepStatus.Completed;
        step.CompletedAt = now;
        step.Message = message ?? step.Message;
        run.CurrentStepIndex = step.SortOrder;
        run.ProgressJson = JsonSerializer.Serialize(checkpoint with { State = "Ready", CurrentStepKey = null, UpdatedAt = now }, CheckpointJsonOptions);
        run.UpdatedAt = now;
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Committed checkpoint and completed workflow {WorkflowId} step {StepKey}", workflowId, stepKey);
        return MapStep(step);
    }

    public async Task<AgentWorkflowDto> CreateFromPlanAsync(
        AgentWorkflowPlanDto plan,
        string userId,
        Guid? sessionId = null,
        CancellationToken cancellationToken = default)
    {
        var tenantId = RequireTenantId();
        var authenticatedUserId = _currentUser.UserId
            ?? throw new InvalidOperationException("User context is required.");
        if (!string.Equals(userId, authenticatedUserId, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("A workflow can only be created for the authenticated user.");

        var run = new AgentWorkflowRun
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = userId,
            SessionId = sessionId,
            TraceId = AuditFields.CurrentTraceId(),
            AgentKey = plan.AgentKey,
            Title = plan.Title,
            Status = AgentWorkflowStatus.Pending,
            CurrentStepIndex = 0,
            StartedAt = DateTime.UtcNow,
            Steps = plan.Steps
                .OrderBy(s => s.SortOrder)
                .Select(s => new AgentWorkflowStep
                {
                    Id = Guid.NewGuid(),
                    StepKey = s.StepKey,
                    Title = s.Title,
                    SortOrder = s.SortOrder,
                    Status = AgentWorkflowStepStatus.Pending
                })
                .ToList()
        };

        _context.AgentWorkflowRuns.Add(run);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created agent workflow {WorkflowId} '{Title}' for user {UserId} with {StepCount} steps",
            run.Id,
            run.Title,
            userId,
            run.Steps.Count);

        return Map(run);
    }

    public Task<AgentWorkflowDto?> GetAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default) =>
        FindAsync(workflowId, userId: null, cancellationToken);

    public Task<AgentWorkflowDto?> GetForUserAsync(
        Guid workflowId,
        string userId,
        CancellationToken cancellationToken = default) =>
        FindAsync(workflowId, userId, cancellationToken);

    private async Task<AgentWorkflowDto?> FindAsync(
        Guid workflowId,
        string? userId,
        CancellationToken cancellationToken)
    {
        var tenantId = RequireTenantId();
        if (!string.IsNullOrWhiteSpace(userId)
            && !string.Equals(userId, _currentUser.UserId, StringComparison.Ordinal))
            return null;

        var query = _context.AgentWorkflowRuns
            .AsNoTracking()
            .Include(r => r.Steps)
            .Where(r => r.TenantId == tenantId && r.Id == workflowId);

        if (!string.IsNullOrWhiteSpace(userId))
            query = query.Where(r => r.UserId == userId);

        var run = await query.FirstOrDefaultAsync(cancellationToken);
        return run is null ? null : Map(run);
    }

    public async Task<IReadOnlyList<AgentWorkflowSummaryDto>> ListRecentAsync(
        string userId,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        var tenantId = RequireTenantId();
        if (!string.Equals(userId, _currentUser.UserId, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Workflow history can only be listed for the authenticated user.");

        var take = Math.Clamp(limit, 1, 100);

        var runs = await _context.AgentWorkflowRuns
            .AsNoTracking()
            .Include(r => r.Steps)
            .Where(r => r.TenantId == tenantId && r.UserId == userId)
            .OrderByDescending(r => r.StartedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

        return runs.Select(r => new AgentWorkflowSummaryDto
        {
            Id = r.Id,
            AgentKey = r.AgentKey,
            Title = r.Title,
            Status = r.Status,
            CurrentStepIndex = r.CurrentStepIndex,
            TotalSteps = r.Steps.Count,
            ResultSummary = r.ResultSummary,
            StartedAt = r.StartedAt,
            CompletedAt = r.CompletedAt
        }).ToList();
    }

    public async Task<AgentWorkflowDto> StartAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.Status = AgentWorkflowStatus.Running;
        run.StartedAt = DateTime.UtcNow;
        run.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Started agent workflow {WorkflowId}", workflowId);
        return Map(run);
    }

    public async Task<AgentWorkflowStepDto> BeginStepAsync(
        Guid workflowId,
        string stepKey,
        string? message = null,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var step = FindStep(run, stepKey);

        step.Status = AgentWorkflowStepStatus.Running;
        step.StartedAt ??= DateTime.UtcNow;
        step.Message = message ?? step.Message;
        run.CurrentStepIndex = step.SortOrder;
        run.Status = AgentWorkflowStatus.Running;
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Began workflow {WorkflowId} step {StepKey}", workflowId, stepKey);
        return MapStep(step);
    }

    public async Task<AgentWorkflowStepDto> CompleteStepAsync(
        Guid workflowId,
        string stepKey,
        string? message = null,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var step = FindStep(run, stepKey);

        step.Status = AgentWorkflowStepStatus.Completed;
        step.CompletedAt = DateTime.UtcNow;
        step.Message = message ?? step.Message;
        run.CurrentStepIndex = step.SortOrder;
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Completed workflow {WorkflowId} step {StepKey}", workflowId, stepKey);
        return MapStep(step);
    }

    public async Task<AgentWorkflowStepDto> FailStepAsync(
        Guid workflowId,
        string stepKey,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var step = FindStep(run, stepKey);
        var safeError = AuditFields.SafeError(errorMessage);

        step.Status = AgentWorkflowStepStatus.Failed;
        step.CompletedAt = DateTime.UtcNow;
        step.Message = safeError;
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogWarning("Failed workflow {WorkflowId} step {StepKey}: {Error}", workflowId, stepKey, safeError);
        return MapStep(step);
    }

    public async Task<AgentWorkflowStepDto> SkipStepAsync(
        Guid workflowId,
        string stepKey,
        string? message = null,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var step = FindStep(run, stepKey);

        step.Status = AgentWorkflowStepStatus.Skipped;
        step.CompletedAt = DateTime.UtcNow;
        step.Message = message ?? step.Message;
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return MapStep(step);
    }

    public async Task<AgentWorkflowDto> CompleteAsync(
        Guid workflowId,
        string? resultSummary = null,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.Status = AgentWorkflowStatus.Completed;
        run.CompletedAt = DateTime.UtcNow;
        run.ResultSummary = resultSummary;
        run.UpdatedAt = DateTime.UtcNow;

        foreach (var pending in run.Steps.Where(s => s.Status == AgentWorkflowStepStatus.Pending))
        {
            pending.Status = AgentWorkflowStepStatus.Skipped;
            pending.CompletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Completed agent workflow {WorkflowId}", workflowId);
        return Map(run);
    }

    public async Task<AgentWorkflowDto> FailAsync(
        Guid workflowId,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        var safeError = AuditFields.SafeError(errorMessage);
        run.Status = AgentWorkflowStatus.Failed;
        run.CompletedAt = DateTime.UtcNow;
        run.ErrorMessage = safeError;
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogWarning("Failed agent workflow {WorkflowId}: {Error}", workflowId, safeError);
        return Map(run);
    }

    public async Task<AgentWorkflowDto> CancelAsync(
        Guid workflowId,
        string? reason = null,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.Status = AgentWorkflowStatus.Cancelled;
        run.CompletedAt = DateTime.UtcNow;
        run.ErrorMessage = AuditFields.SafeError(reason);
        run.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Map(run);
    }

    public async Task UpdateProgressJsonAsync(
        Guid workflowId,
        string progressJson,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.ProgressJson = progressJson;
        run.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task SetStatusAsync(
        Guid workflowId,
        AgentWorkflowStatus status,
        CancellationToken cancellationToken = default)
    {
        var run = await LoadTrackedAsync(workflowId, cancellationToken);
        run.Status = status;
        run.UpdatedAt = DateTime.UtcNow;
        if (status is AgentWorkflowStatus.Completed or AgentWorkflowStatus.Failed or AgentWorkflowStatus.Cancelled
            or AgentWorkflowStatus.Approved or AgentWorkflowStatus.Rejected
            or AgentWorkflowStatus.Executed or AgentWorkflowStatus.ExecutionFailed)
            run.CompletedAt ??= DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    private Guid RequireTenantId() =>
        _currentUser.TenantId is Guid tenantId && tenantId != Guid.Empty
            ? tenantId
            : throw new InvalidOperationException("Tenant context is required.");

    private async Task<AgentWorkflowRun> LoadTrackedAsync(Guid workflowId, CancellationToken cancellationToken)
    {
        var tenantId = RequireTenantId();
        var run = await _context.AgentWorkflowRuns
            .Include(r => r.Steps)
            .FirstOrDefaultAsync(
                r => r.TenantId == tenantId && r.Id == workflowId,
                cancellationToken);

        return run ?? throw new InvalidOperationException($"Workflow '{workflowId}' was not found.");
    }

    private static AgentWorkflowStep FindStep(AgentWorkflowRun run, string stepKey) =>
        run.Steps.FirstOrDefault(s => string.Equals(s.StepKey, stepKey, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"Step '{stepKey}' was not found on workflow '{run.Id}'.");

    private static AgentWorkflowDto Map(AgentWorkflowRun run) => new()
    {
        Id = run.Id,
        AgentKey = run.AgentKey,
        Title = run.Title,
        Status = run.Status,
        CurrentStepIndex = run.CurrentStepIndex,
        ResultSummary = run.ResultSummary,
        ErrorMessage = run.ErrorMessage,
        SessionId = run.SessionId,
        StartedAt = run.StartedAt,
        CompletedAt = run.CompletedAt,
        Steps = run.Steps.OrderBy(s => s.SortOrder).Select(MapStep).ToList()
    };

    private static AgentWorkflowStepDto MapStep(AgentWorkflowStep step) => new()
    {
        Id = step.Id,
        StepKey = step.StepKey,
        Title = step.Title,
        Status = step.Status,
        SortOrder = step.SortOrder,
        Message = step.Message,
        StartedAt = step.StartedAt,
        CompletedAt = step.CompletedAt
    };
}
