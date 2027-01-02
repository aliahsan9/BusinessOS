using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Nalva;
using BusinessOS.Domain.Entities;
using BusinessOS.Infrastructure.AI.Nalva;
using BusinessOS.Infrastructure.Data;
using BusinessOS.UnitTests.Common;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BusinessOS.UnitTests.AI;

public sealed class NalvaEventDispatchRecoveryTests
{
    [Fact]
    public async Task DispatchPendingAsync_RecoversStaleClaimWithoutReplayingAnExistingWorkflow()
    {
        var (db, tenantId, tenantProvider) = TenantDatabase.Open();
        var definition = new NalvaWorkflowDefinition
        {
            Key = "event-customer-created",
            Name = "Customer created handler",
            Description = "Test workflow",
            TriggerKind = "Event",
            TriggerEvent = NalvaEventNames.CustomerRegistered,
            IsActive = true,
            StepsJson = "[]"
        };
        var eventRow = new NalvaBusinessEvent
        {
            Name = NalvaEventNames.CustomerRegistered,
            PayloadJson = "{}",
            Status = "Running",
            Attempt = 0,
            CorrelationId = "event-correlation-1",
            UpdatedAt = DateTime.UtcNow.AddMinutes(-20)
        };
        db.NalvaWorkflowDefinitions.Add(definition);
        db.NalvaBusinessEvents.Add(eventRow);
        await db.SaveChangesAsync();

        var workflowCorrelation = eventRow.CorrelationId + ":" + definition.Id.ToString("N");
        db.NalvaWorkflowRuns.Add(new NalvaWorkflowRun
        {
            DefinitionId = definition.Id,
            Status = NalvaStatuses.Running,
            ContextJson = "{}",
            StepsSnapshotJson = "[]",
            CorrelationId = workflowCorrelation,
            TriggerSource = "Event"
        });
        await db.SaveChangesAsync();

        var workflows = new Mock<INalvaWorkflowEngine>(MockBehavior.Strict);
        var services = new ServiceCollection();
        services.AddScoped(_ => db);
        services.AddScoped<ITenantProvider>(_ => tenantProvider);
        services.AddScoped(_ => new NalvaEventWorker(db, workflows.Object, NullLogger<NalvaEventWorker>.Instance));
        using var provider = services.BuildServiceProvider();
        var dispatcher = new NalvaEventDispatcher(
            provider.GetRequiredService<IServiceScopeFactory>(),
            new NalvaEventWorker(db, workflows.Object, NullLogger<NalvaEventWorker>.Instance),
            NullLogger<NalvaEventDispatcher>.Instance);

        var dispatched = await dispatcher.DispatchPendingAsync();

        dispatched.Should().Be(0);
        eventRow.Status.Should().Be("Processed");
        eventRow.Attempt.Should().Be(1);
        eventRow.WorkflowsStarted.Should().Be(0);
        db.NalvaWorkflowRuns.Count(x => x.DefinitionId == definition.Id).Should().Be(1);
        workflows.Verify(x => x.RunAsync(
            It.IsAny<Guid>(),
            It.IsAny<string?>(),
            It.IsAny<NalvaWorkflowRunOptions>(),
            It.IsAny<CancellationToken>()), Times.Never);
        await db.DisposeAsync();
    }
}
