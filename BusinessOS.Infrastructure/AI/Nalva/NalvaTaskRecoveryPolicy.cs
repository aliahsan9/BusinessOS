using BusinessOS.Application.Features.Nalva;

namespace BusinessOS.Infrastructure.AI.Nalva;

/// <summary>
/// Chooses a conservative recovery outcome for a task whose worker lease expired.
/// A task with a persisted execution is never automatically replayed because a tool
/// may already have produced an external side effect.
/// </summary>
public static class NalvaTaskRecoveryPolicy
{
    public static NalvaTaskRecoveryDecision Decide(
        string? executionStatus,
        int attempt,
        int maxAttempts)
    {
        if (string.IsNullOrWhiteSpace(executionStatus))
        {
            var nextAttempt = Math.Max(0, attempt) + 1;
            var exhausted = nextAttempt >= Math.Max(1, maxAttempts);

            return exhausted
                ? new NalvaTaskRecoveryDecision(
                    NalvaStatuses.DeadLetter,
                    "The worker stopped before creating an execution record and the task exhausted its retry budget.",
                    NalvaErrorClass.Transient,
                    IncrementAttempt: true)
                : new NalvaTaskRecoveryDecision(
                    NalvaStatuses.Queued,
                    "Recovered after a worker interruption before execution began. The task was safely returned to the queue.",
                    NalvaErrorClass.Transient,
                    IncrementAttempt: true);
        }

        if (string.Equals(executionStatus, NalvaStatuses.Completed, StringComparison.OrdinalIgnoreCase))
        {
            return new NalvaTaskRecoveryDecision(
                NalvaStatuses.Completed,
                "Recovered task state from its completed execution record.",
                NalvaErrorClass.None,
                IncrementAttempt: false);
        }

        if (string.Equals(executionStatus, NalvaStatuses.AwaitingApproval, StringComparison.OrdinalIgnoreCase))
        {
            return new NalvaTaskRecoveryDecision(
                NalvaStatuses.AwaitingApproval,
                "Recovered task state from its execution waiting for human approval.",
                NalvaErrorClass.None,
                IncrementAttempt: false);
        }

        if (string.Equals(executionStatus, NalvaStatuses.Cancelled, StringComparison.OrdinalIgnoreCase))
        {
            return new NalvaTaskRecoveryDecision(
                NalvaStatuses.Cancelled,
                "Recovered task state from its cancelled execution.",
                NalvaErrorClass.None,
                IncrementAttempt: false);
        }

        return new NalvaTaskRecoveryDecision(
            NalvaStatuses.DeadLetter,
            "Execution was interrupted after it started. External effects may already have occurred; inspect the execution before retrying.",
            NalvaErrorClass.Uncertain,
            IncrementAttempt: false,
            MarkExecutionInterrupted: string.Equals(
                executionStatus,
                NalvaStatuses.Running,
                StringComparison.OrdinalIgnoreCase));
    }
}

public sealed record NalvaTaskRecoveryDecision(
    string Status,
    string Message,
    string ErrorClass,
    bool IncrementAttempt,
    bool MarkExecutionInterrupted = false);
