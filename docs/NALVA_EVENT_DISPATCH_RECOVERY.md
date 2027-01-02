# Nalva event dispatch recovery

The event outbox stores tenant-scoped business events before background dispatch. A dispatcher claims a pending event by atomically changing its status to Running and updating its timestamp.

## Abandoned claims

If an event remains Running for more than ten minutes, a later dispatcher pass treats the claim as abandoned. It returns the event to Pending and increments its attempt count. Claims that have exhausted the configured retry limit move to DeadLetter for operator review.

The ten-minute claim timeout is a recovery threshold, not a guarantee that every workflow finishes within ten minutes. Workflow runs may outlive a dispatcher process.

## Duplicate prevention

Each matched workflow uses a stable correlation identifier derived from the event correlation ID and workflow definition ID. Before starting a workflow, the dispatcher checks for an existing tenant-owned workflow run with that exact correlation ID.

If one already exists, the dispatcher does not replay its steps. This is deliberate: a previous process may have completed one or more external or business side effects before it stopped. The existing workflow run remains the durable record for inspection and reconciliation.

A stale event can therefore be marked Processed after confirming that its workflow run already exists, even if that workflow run itself is still Running, AwaitingApproval, or Failed. Workflow-run recovery and operator reconciliation are separate concerns; this dispatcher does not claim to resume an interrupted workflow.

## Operational behavior

- Events without matching active definitions are processed with zero workflows started.
- Failed dispatch attempts use bounded retries and exponential delay; exhausted events become DeadLetter.
- Recovered claims do not imply exactly-once delivery or exactly-once side effects.
- Do not delete or rewrite correlation IDs when manually reconciling an event.
- Long-running workflow execution needs its own checkpoint/heartbeat and recovery contract (see issue #44).

## Verification

The backend CI build and test suite are the required verification for dispatcher changes. The current unit-test database uses EF Core InMemory, which does not support the atomic `ExecuteUpdateAsync` claim operation; avoid replacing that atomic claim with a non-atomic read/update solely to accommodate a unit-test provider.
