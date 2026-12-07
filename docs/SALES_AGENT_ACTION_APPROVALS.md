# Sales Agent Action Proposal and Execution Workflow

## Current scope

The current persisted proposal flow supports one action type: SendCustomerFollowUp. It allows the Sales Agent to prepare a customer follow-up email, a permitted human to review it, and a separate API call to execute the approved action.

This is not a general outbound messaging platform. The implemented delivery path uses the configured email notification service. WhatsApp, SMS, social posting, and other external actions must not be represented as supported by this endpoint.

## API

All routes are under the authenticated agent group and the versioned business API prefix /api/v1.

| Method | Path | Purpose |
|---|---|---|
| POST | /api/v1/agents/actions/proposals | Create a pending proposal |
| GET | /api/v1/agents/actions/proposals?pendingOnly=true&limit=50 | List current tenant proposals |
| GET | /api/v1/agents/actions/proposals/{proposalId} | Retrieve a tenant-owned proposal |
| POST | /api/v1/agents/actions/proposals/{proposalId}/decision | Approve or reject |
| POST | /api/v1/agents/actions/proposals/{proposalId}/execute | Execute an approved proposal |

Decision request:

~~~json
{
  "decision": "approved",
  "comment": "Reviewed by the business owner."
}
~~~

## Proposal constraints

- Only the supported SendCustomerFollowUp action type is accepted.
- The payload must be a JSON object and is size-limited by the endpoint validation.
- The title, summary, comment, and optional expiry have explicit length/time limits.
- Proposal records are stored as tenant-scoped AgentWorkflowRun records with AwaitingApproval status.
- Proposal creation and decision events are written to the audit log.
- Proposal reads and decisions are filtered by the authenticated tenant.
- Owner, Admin, and Manager roles can decide and execute the supported action.

## Lifecycle

~~~mermaid
stateDiagram-v2
    [*] --> AwaitingApproval: Create proposal
    AwaitingApproval --> Approved: Human approves
    AwaitingApproval --> Rejected: Human rejects
    Approved --> Executing: Execute endpoint claims proposal
    Executing --> Executed: Email provider accepts message
    Executing --> ExecutionFailed: Provider unavailable or delivery error
~~~

**Approval is not execution.** The decision endpoint records consent and updates the proposal status. It does not send a message or mutate the customer/order/invoice records.

## Execution safeguards

Before delivery, the execute endpoint:
1. Requires a resolved tenant.
2. Requires Owner, Admin, or Manager role.
3. Revalidates that the tenant's Sales Agent follow-up capability is active and explicitly allowed.
4. Loads the proposal by proposal ID, tenant ID, and Sales Agent key.
5. Requires the proposal to be Approved.
6. Validates the action type and deserializes the payload.
7. Loads the active customer within the same tenant.
8. Validates the customer's email address.
9. Uses a SQL Server transaction and a compare-and-set state transition to claim the proposal for one execution attempt.
10. Writes audit events and calls the configured email service.

The proposal ID is used as the idempotency/claim key. Automatic SMTP retries are disabled. If the provider may have accepted a message before a cancellation or ambiguous failure, the system avoids an automatic retry to prevent duplicate customer emails. Manual reconciliation may be required.

## Configuration

Email delivery must be enabled and correctly configured in the API environment. See [Configuration](Configuration.md). If the email service reports that delivery is unavailable, the proposal is marked as failed and no automatic retry is performed.

## Contributor requirements

- Do not expand supported action types without explicit validation and an action-specific execution implementation.
- Keep proposal decision separate from execution.
- Recheck permissions, tenant ownership, customer state, and action payload at execution time.
- Keep the execution claim atomic and idempotent.
- Add tests for cross-tenant access, role denial, invalid payloads, inactive/missing customers, duplicate execution, provider unavailable, and ambiguous delivery failures.
- Never put SMTP credentials or customer personal data in logs.
