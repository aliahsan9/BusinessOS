using BusinessOS.Application.Features.Nalva;
using BusinessOS.Infrastructure.AI.Nalva;
using FluentAssertions;

namespace BusinessOS.UnitTests.AI;

public class NalvaTaskRecoveryPolicyTests
{
    [Fact]
    public void MissingExecution_RequeuesWhenRetryBudgetRemains()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(null, attempt: 0, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.Queued);
        decision.IncrementAttempt.Should().BeTrue();
        decision.ErrorClass.Should().Be(NalvaErrorClass.Transient);
    }

    [Fact]
    public void MissingExecution_DeadLettersWhenRetryBudgetIsExhausted()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(null, attempt: 2, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.DeadLetter);
        decision.IncrementAttempt.Should().BeTrue();
    }

    [Fact]
    public void CompletedExecution_ReconcilesTaskAsCompleted()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(NalvaStatuses.Completed, attempt: 0, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.Completed);
        decision.MarkExecutionInterrupted.Should().BeFalse();
    }

    [Fact]
    public void ApprovalExecution_ReconcilesTaskAsAwaitingApproval()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(NalvaStatuses.AwaitingApproval, attempt: 0, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.AwaitingApproval);
    }

    [Fact]
    public void RunningExecution_IsDeadLetteredInsteadOfReplayed()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(NalvaStatuses.Running, attempt: 0, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.DeadLetter);
        decision.ErrorClass.Should().Be(NalvaErrorClass.Uncertain);
        decision.MarkExecutionInterrupted.Should().BeTrue();
    }

    [Fact]
    public void CancelledExecution_ReconcilesTaskAsCancelled()
    {
        var decision = NalvaTaskRecoveryPolicy.Decide(NalvaStatuses.Cancelled, attempt: 0, maxAttempts: 3);

        decision.Status.Should().Be(NalvaStatuses.Cancelled);
    }
}
