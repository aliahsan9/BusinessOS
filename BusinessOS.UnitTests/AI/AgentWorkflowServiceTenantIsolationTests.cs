using BusinessOS.Application.Common.Interfaces;
using BusinessOS.Application.Features.Agents.DTOs;
using BusinessOS.Domain.Enums;
using BusinessOS.Infrastructure.AI.Agents;
using BusinessOS.UnitTests.Common;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BusinessOS.UnitTests.AI;

public class AgentWorkflowServiceTenantIsolationTests
{
    [Fact]
    public async Task WorkflowReadsAndUpdates_AreRestrictedToTheAuthenticatedTenant()
    {
        var databaseName = Guid.NewGuid().ToString("N");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (contextA, _, _) = TenantDatabase.Open(tenantA, databaseName);
        var (contextB, _, _) = TenantDatabase.Open(tenantB, databaseName);
        await using var _ = contextA;
        await using var __ = contextB;

        var serviceA = CreateService(contextA, tenantA, "user-a");
        var created = await serviceA.CreateFromPlanAsync(
            new AgentWorkflowPlanDto
            {
                AgentKey = "adam",
                Title = "Tenant A workflow",
                Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
                Steps =
                [
                    new AgentPlannedStepDto
                    {
                        StepKey = "read_inventory",
                        Title = "Read inventory",
                        SortOrder = 0
                    }
                ]
            },
            "user-a");

        var serviceB = CreateService(contextB, tenantB, "user-b");

        (await serviceB.GetAsync(created.Id)).Should().BeNull();
        (await serviceB.GetForUserAsync(created.Id, "user-a")).Should().BeNull();
        (await serviceB.ListRecentAsync("user-b")).Should().BeEmpty();

        var act = () => serviceB.StartAsync(created.Id);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*was not found*");

        (await serviceA.GetForUserAsync(created.Id, "user-a")).Should().NotBeNull();
        (await serviceA.ListRecentAsync("user-a")).Should().ContainSingle();
    }

    [Fact]
    public async Task WorkflowCannotBeCreatedOrListedOnBehalfOfAnotherUser()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = CreateService(context, tenantId, "authenticated-user");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Unauthorized workflow",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow
        };

        var create = () => service.CreateFromPlanAsync(plan, "different-user");
        await create.Should().ThrowAsync<UnauthorizedAccessException>();

        var list = () => service.ListRecentAsync("different-user");
        await list.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task WorkflowRecoveryDiagnostics_AreTenantScopedAndFlagRunningStepsForReconciliation()
    {
        var databaseName = Guid.NewGuid().ToString("N");
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (contextA, _, _) = TenantDatabase.Open(tenantA, databaseName);
        var (contextB, _, _) = TenantDatabase.Open(tenantB, databaseName);
        await using var _ = contextA;
        await using var __ = contextB;

        var serviceA = CreateService(contextA, tenantA, "user-a");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Recoverable workflow",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
            Steps =
            [
                new AgentPlannedStepDto { StepKey = "read_inventory", Title = "Read inventory", SortOrder = 0 }
            ]
        };
        var workflow = await serviceA.CreateFromPlanAsync(plan, "user-a");
        await serviceA.InitializeCheckpointAsync(workflow.Id, new AgentWorkflowCheckpointDto
        {
            OriginalRequest = "summarize inventory",
            AgentKey = "adam",
            Intent = plan.Intent,
            SessionId = Guid.NewGuid(),
            Request = new AgentChatRequest { Message = "summarize inventory" },
            Plan = plan,
            ExecutionState = new AgentExecutionState()
        });
        await serviceA.BeginStepAsync(workflow.Id, "read_inventory", "Read inventory");

        var recovery = await serviceA.GetRecoveryStatusAsync(workflow.Id);
        recovery.Should().NotBeNull();
        recovery!.CheckpointVersion.Should().Be(1);
        recovery.RecoveryState.Should().Be("ReconciliationRequired");
        recovery.RequiresReconciliation.Should().BeTrue();
        recovery.CanResume.Should().BeFalse();
        recovery.CurrentStepKey.Should().Be("read_inventory");

        var serviceB = CreateService(contextB, tenantB, "user-b");
        (await serviceB.GetRecoveryStatusAsync(workflow.Id)).Should().BeNull();
    }

    [Fact]
    public async Task CompletingStep_CommitsStepAndVersionedCheckpointTogether()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = CreateService(context, tenantId, "user-a");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Checkpoint commit",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
            Steps = [new AgentPlannedStepDto { StepKey = "read_inventory", Title = "Read inventory", SortOrder = 0 }]
        };
        var workflow = await service.CreateFromPlanAsync(plan, "user-a");
        await service.InitializeCheckpointAsync(workflow.Id, new AgentWorkflowCheckpointDto
        {
            OriginalRequest = "summarize inventory",
            AgentKey = "adam",
            Intent = plan.Intent,
            SessionId = Guid.NewGuid(),
            Request = new AgentChatRequest { Message = "summarize inventory" },
            Plan = plan,
            ExecutionState = new AgentExecutionState()
        });
        await service.BeginStepAsync(workflow.Id, "read_inventory");
        var state = new AgentExecutionState();
        state.Set("result", "persisted");
        var checkpoint = new AgentWorkflowCheckpointDto
        {
            OriginalRequest = "summarize inventory",
            AgentKey = "adam",
            Intent = plan.Intent,
            SessionId = Guid.NewGuid(),
            Request = new AgentChatRequest { Message = "summarize inventory" },
            Plan = plan,
            ExecutionState = state,
            State = "Ready"
        };

        var completed = await service.CompleteStepWithCheckpointAsync(
            workflow.Id, "read_inventory", "Inventory loaded", checkpoint);

        completed.Status.Should().Be(AgentWorkflowStepStatus.Completed);
        var recovery = await service.GetRecoveryStatusAsync(workflow.Id);
        recovery!.CheckpointVersion.Should().Be(1);
        recovery.RecoveryState.Should().Be("Ready");
        recovery.CompletedSteps.Should().Equal("read_inventory");
        recovery.RequiresReconciliation.Should().BeFalse();
    }

    [Fact]
    public async Task Reconciliation_RequiresOperatorConfirmationAndNeverExecutesTheStep()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = CreateService(context, tenantId, "user-a");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Interrupted write",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
            Steps = [new AgentPlannedStepDto { StepKey = "create_invoice", Title = "Create invoice", SortOrder = 0 }]
        };
        var workflow = await service.CreateFromPlanAsync(plan, "user-a");
        await service.InitializeCheckpointAsync(workflow.Id, new AgentWorkflowCheckpointDto
        {
            OriginalRequest = "create invoice",
            AgentKey = "adam",
            Intent = plan.Intent,
            SessionId = Guid.NewGuid(),
            Request = new AgentChatRequest { Message = "create invoice" },
            Plan = plan,
            ExecutionState = new AgentExecutionState(),
            State = "Executing",
            CurrentStepKey = "create_invoice"
        });
        await service.BeginStepAsync(workflow.Id, "create_invoice");

        var recovery = await service.ReconcileInterruptedStepAsync(workflow.Id, new AgentWorkflowReconciliationRequest
        {
            StepKey = "create_invoice",
            SideEffectApplied = true,
            OperatorNote = "Verified invoice INV-104 already exists."
        });

        recovery.Should().NotBeNull();
        recovery!.RecoveryState.Should().Be("Ready");
        recovery.RequiresReconciliation.Should().BeFalse();
        recovery.CanResume.Should().BeFalse();
        recovery.CompletedSteps.Should().Contain("create_invoice");
        recovery.LastReconciliation.Should().NotBeNull();
        recovery.LastReconciliation!.SideEffectApplied.Should().BeTrue();
        recovery.LastReconciliation.OperatorUserId.Should().Be("user-a");

        var workflowAfter = await service.GetAsync(workflow.Id);
        workflowAfter!.Steps.Single().Status.Should().Be(AgentWorkflowStepStatus.Completed);
    }

    [Fact]
    public async Task Reconciliation_WhenOperatorConfirmsNoSideEffect_ResetsStepToPendingWithoutExecutingIt()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = CreateService(context, tenantId, "user-a");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Interrupted read",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
            Steps = [new AgentPlannedStepDto { StepKey = "read_inventory", Title = "Read inventory", SortOrder = 0 }]
        };
        var workflow = await service.CreateFromPlanAsync(plan, "user-a");
        await service.InitializeCheckpointAsync(workflow.Id, new AgentWorkflowCheckpointDto
        {
            OriginalRequest = "read inventory",
            AgentKey = "adam",
            Intent = plan.Intent,
            SessionId = Guid.NewGuid(),
            Request = new AgentChatRequest { Message = "read inventory" },
            Plan = plan,
            ExecutionState = new AgentExecutionState(),
            State = "ReconciliationRequired",
            CurrentStepKey = "read_inventory"
        });
        await service.BeginStepAsync(workflow.Id, "read_inventory");

        var recovery = await service.ReconcileInterruptedStepAsync(workflow.Id, new AgentWorkflowReconciliationRequest
        {
            StepKey = "read_inventory",
            SideEffectApplied = false,
            OperatorNote = "Verified no inventory request was submitted."
        });

        recovery.Should().NotBeNull();
        recovery!.RecoveryState.Should().Be("Ready");
        recovery.PendingSteps.Should().Contain("read_inventory");
        recovery.LastReconciliation!.SideEffectApplied.Should().BeFalse();
        (await service.GetAsync(workflow.Id))!.Steps.Single().Status.Should().Be(AgentWorkflowStepStatus.Pending);
    }

    [Fact]
    public async Task Reconciliation_IsRejectedForNonOwnerAdmin()
    {
        var (context, tenantId, _) = TenantDatabase.Open();
        await using var _ = context;
        var service = CreateService(context, tenantId, "user-a");
        var plan = new AgentWorkflowPlanDto
        {
            AgentKey = "adam",
            Title = "Restricted reconciliation",
            Intent = BusinessOS.Application.Features.AI.Enums.AiCopilotIntent.Workflow,
            Steps = [new AgentPlannedStepDto { StepKey = "read_inventory", Title = "Read inventory", SortOrder = 0 }]
        };
        var workflow = await service.CreateFromPlanAsync(plan, "user-a");
        await service.InitializeCheckpointAsync(workflow.Id, new AgentWorkflowCheckpointDto
        {
            State = "ReconciliationRequired",
            CurrentStepKey = "read_inventory",
            Plan = plan,
            Request = new AgentChatRequest { Message = "read inventory" }
        });
        await service.BeginStepAsync(workflow.Id, "read_inventory");

        var nonAdmin = new Mock<ICurrentUserService>();
        nonAdmin.SetupGet(user => user.TenantId).Returns(tenantId);
        nonAdmin.SetupGet(user => user.UserId).Returns("user-a");
        nonAdmin.SetupGet(user => user.Roles).Returns([]);
        var restricted = new AgentWorkflowService(context, nonAdmin.Object, NullLogger<AgentWorkflowService>.Instance);

        var act = () => restricted.ReconcileInterruptedStepAsync(workflow.Id, new AgentWorkflowReconciliationRequest
        {
            StepKey = "read_inventory",
            SideEffectApplied = false,
            OperatorNote = "No side effect."
        });
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    private static AgentWorkflowService CreateService(
        BusinessOS.Infrastructure.Data.BusinessOSDbContext context,
        Guid tenantId,
        string userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(user => user.TenantId).Returns(tenantId);
        currentUser.SetupGet(user => user.UserId).Returns(userId);
        currentUser.SetupGet(user => user.Roles).Returns(["Owner"]);

        return new AgentWorkflowService(
            context,
            currentUser.Object,
            NullLogger<AgentWorkflowService>.Instance);
    }
}
