# Nalva durable task recovery

## Problem

Nalva tasks are persisted in SQL Server and claimed by `NalvaTaskProcessor`. A process termination after a task changes to `Running` can leave the task permanently stuck. Blindly putting every stale task back into the queue is unsafe: the previous worker may already have called an external provider or completed a business mutation.

## Recovery contract

The processor treats a running task as stale after 10 minutes. The current execution engine has a bounded execution budget (120 seconds), so this threshold is intentionally longer than an expected normal run.

For each stale task, recovery inspects the latest tenant-matched `NalvaExecution`:

| Persisted execution | Recovery result | Reason |
|---|---|---|
| No execution record | Requeue, or dead-letter if attempts are exhausted | The execution engine did not persist an execution before the interruption; no tool execution began. |
| Completed | Mark task completed | Reconcile the task from the durable execution result. |
| Awaiting approval | Restore awaiting-approval state | Preserve the human approval boundary. |
| Cancelled | Mark task cancelled | Reconcile the terminal state. |
| Running or any other uncertain state | Dead-letter; mark a still-running execution failed | Never automatically replay a task that may have produced an external side effect. |

Recovery clears the abandoned claim token, records a diagnostic message, updates the lease timestamp, and uses a conditional status update so two processors cannot both recover the same task.

## Operational behavior

- Recovery runs as part of the existing task processor loop; no additional service or database migration is required.
- Tasks that are safely requeued increment their attempt count and become eligible for the normal queue poll.
- Dead-lettered tasks require operator review. A human must verify the external system and business records before using the existing retry action.
- A completed execution is reconciled as completed. Recurring task creation is not replayed during recovery; this avoids creating duplicate schedules after an ambiguous process interruption.
- Cancellation is respected during polling and task iteration.
- Recovery logs include task, tenant, new status, and execution identifiers, but not task arguments, prompts, credentials, or customer payloads.

## Limits and follow-up

This is a conservative crash-recovery layer, not exactly-once execution. External systems do not participate in the SQL Server transaction. Integrations should continue to use provider idempotency keys where supported, and all mutating tools should have explicit retry semantics.

The next reliability increment should add an execution lease/heartbeat for work that can legitimately exceed the current bounded execution window, plus an operator-facing dead-letter inspection and reconciliation workflow. Do not shorten the stale threshold without that heartbeat.

## Verification

The unit suite covers recovery decisions for missing, completed, approval-pending, cancelled, and interrupted executions. Integration verification should additionally cover concurrent recovery attempts, process termination between claim and execution creation, and tenant isolation against SQL Server.
