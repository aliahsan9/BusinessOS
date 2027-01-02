# Agent Workforce — Runtime and Safety

## Purpose

This document explains the AI employee capabilities currently present in BusinessOS and the boundaries contributors must preserve when extending them.

## Main implementation areas

- BusinessOS.Domain/Entities/AgentProfile.cs: shared system persona or tenant-specific employee override.
- BusinessOS.Domain/Entities/AgentWorkflowRun.cs: tenant-scoped workflow execution record, including agent key, initiating user, status, progress, summary, and error fields.
- BusinessOS.Domain/Entities/AgentWorkflowStep.cs: ordered workflow step state.
- BusinessOS.Infrastructure/AI/Agents/AgentEmployeeService.cs: employee chat service.
- BusinessOS.Infrastructure/AI/Agents/AgentWorkflowService.cs: workflow persistence and retrieval.
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentRuntimeOrchestrator.cs: runtime coordination across intent parsing, planning, workflows, tool execution, copilot context, memory, and insights.
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentToolExecutor.cs: server-side employee allowlist, user permission, and tool execution checks.
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentToolRiskClassifier.cs: risk classification and approval guard.
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentActionLogger.cs: action/observability logging.
- BusinessOS.API/Endpoints/AgentEndpoints.cs: HTTP surface for employee chat, configuration, activation, permissions, proposals, workflows, and voice-related operations.

## Employee profiles and tenant overrides

System profiles define the default employee catalog. Tenant-specific changes create or update a profile override for the current tenant. The configuration endpoint exposes a constrained set of editable profile fields; protected persona/system prompt metadata and tool permissions are handled through separate server-controlled operations.

Relevant endpoints (business API prefix /api/v1):

- GET /agents/employees
- PUT /agents/employees/{agentKey}/activation
- PUT /agents/employees/{agentKey}/configuration
- GET /agents/employees/{agentKey}/permissions
- PUT /agents/employees/{agentKey}/permissions

All routes are under the authenticated agent endpoint group. Tenant Owner/Admin restrictions apply to employee management operations.

## Chat and workflow execution

- POST /agents/chat handles a chat request.
- POST /agents/chat/stream streams agent progress and response chunks.
- GET /agents/workflows lists the current tenant's workflow runs.
- GET /agents/workflows/{workflowId} retrieves a workflow within the current tenant.

The runtime combines persona resolution, intent parsing, planning, context assembly, memory, a model tool loop, and the registered tool executor. Workflow runs and steps are persisted to SQL Server through EF Core.

A persisted workflow run is not by itself proof of a durable scheduler, crash-safe resume, or exactly-once execution. Those guarantees require separate implementation and tests.

## Tool authorization and risk

Tool execution requires both:
1. The authenticated user's BusinessOS permission for the tool.
2. The selected employee's effective tenant profile to allow the tool.

The server enforces these checks in the execution path, including retry paths. A model-generated tool call cannot select a different tenant or bypass the selected employee's allowlist.

The risk classifier groups tools into read-only, low, high, and critical categories. Unknown/unclassified tools default to Critical. The current guard requires explicit confirmation for every non-read-only tool. Do not weaken this default by relying on prompt wording.

## Action proposal lifecycle

The Sales Agent action proposal flow currently supports the SendCustomerFollowUp proposal type.

- POST /agents/actions/proposals creates a pending proposal.
- GET /agents/actions/proposals lists the current tenant's proposals.
- GET /agents/actions/proposals/{proposalId} retrieves a tenant-owned proposal.
- POST /agents/actions/proposals/{proposalId}/decision records approval or rejection.
- POST /agents/actions/proposals/{proposalId}/execute performs the separate execution step after the required checks.

Approval is consent to proceed; it is not execution. The execute endpoint revalidates tenant capability and proposal state before performing the supported operation. Do not generalize this one supported action into a claim that all outbound channels or all agent writes are available.

## Existing AI employee management behavior

Tenant admins can:
- activate/deactivate an employee (with protection for the current default employee);
- customize display name, role title, specialty, and default language;
- set a constrained allowed-tool list and per-agent autonomy level (within the company ceiling);
- inspect agent audit history.

Changes to an agent's autonomy level are written to the tenant audit log with the acting user, agent key, previous level, new level, and timestamp. Reapplying the same level does not create a duplicate policy-change entry.

Deactivation is also a stop request for that employee: queued tasks for the agent are cancelled and running executions receive a persisted cancellation request. The execution engine checks that flag before each subsequent tool call. A tool call already in progress may finish; deactivation does not roll back external side effects. Reactivating the employee does not clear cancellation requests or replay cancelled tasks.

Supported language codes for employee defaults include en, ur, ur-Latn, and ar. Conversation-level language selection and voice preferences have their own behavior; see [Navla language and voice](Sophia-Language.md).

## Company emergency stop

The Nalva workforce emergency stop is persisted in company settings and enforced by the `/nalva` execution engine and its task queue. Enabling it prevents new workforce runs, pauses queued tasks, requests cancellation of running executions, and is rechecked before each subsequent tool call. Paused tasks remain paused after the stop is cleared and must be resumed by a user with `Nalva.Manage` permission. It does not disable the separate legacy `/agents` conversational runtime or external systems already processing a request.

A tool call that was already executing when the stop was enabled cannot be rolled back by the application; it may finish within its existing timeout. The engine will not begin the next planned tool call. Do not describe this as transactional rollback or instantaneous cancellation of an external provider request.

## Contributor rules

- Keep tenant identity derived from authenticated server context.
- Keep the emergency stop tenant-scoped, permission-gated, audited, and enforced server-side; never rely on the UI toggle alone.
- Enforce user permissions and employee allowlists in backend code.
- Classify every new tool; unknown tools must remain fail-closed.
- Treat writes as explicit proposals/confirmed operations.
- Make tool operations idempotent where retries are possible.
- Record useful workflow/action outcomes without logging secrets or private prompt contents.
- Add tests for tenant isolation, denied tools, user-permission failures, retry paths, and approval/execution transitions.
- Document exactly which action types and connectors are implemented versus planned.

## Related docs

- [AI Agent](AI-Agent.md)
- [Agent Tool Permissions](AGENT_TOOL_PERMISSIONS.md)
- [Agent Tenant Activation](AGENT_TENANT_ACTIVATION.md)
- [Agent Tenant Configuration](AGENT_TENANT_CONFIGURATION.md)
- [Sales Agent Approvals](SALES_AGENT_ACTION_APPROVALS.md)
- [RAG](RAG.md)

## Agent delegation context boundary

A delegated child receives only the object explicitly supplied in the delegation tool's `context` field. The orchestrator does not forward the parent's complete argument payload to inline child executions or queued child tasks. If no context object is provided, the child receives an empty object. The receiving agent is reloaded and checked against its own active status, tool allowlist, tenant, permissions, autonomy level, and approval rules. Delegation does not transfer the requesting agent's permissions.


## Durable workflow checkpoints and recovery diagnostics

Workflow runs created by the employee runtime persist a versioned checkpoint in the existing ProgressJson field. Version 1 records the original request, resolved plan, language/session context, page context, and execution state. A successful step and its updated checkpoint are committed together.

The authenticated, tenant-scoped endpoint GET /api/v1/agents/workflows/{workflowId}/recovery reports completed and pending steps, checkpoint compatibility, and whether an in-flight step needs reconciliation. A step left Running after a process interruption is treated as outcome-unknown: operators must verify the external effect before retrying. This endpoint is diagnostic only and never replays tools.

Legacy progress JSON is reported as unavailable for automatic recovery. This first slice intentionally does not claim automatic resume or exactly-once execution; safe resume requires a later operator-approved execution path with tool-level idempotency/reconciliation guarantees.

Tenant Owners/Admins can explicitly reconcile a matching interrupted step through POST /api/v1/agents/workflows/{workflowId}/recovery/reconcile. The request includes the step key, whether the external side effect was verified as applied, and an operator note. The server records the operator identity and timestamp in the versioned checkpoint and updates the step in the same database save:

- If the operator confirms the effect was applied, the step is marked Completed so it will not be repeated.
- If the operator confirms no effect was applied, the step is reset to Pending for a future controlled-resume implementation.
- The endpoint never invokes a tool, retries an operation, or claims that the workflow can already resume. Recovery diagnostics continue to return CanResume=false.

Example request:

```json
{
  "stepKey": "create_invoice",
  "sideEffectApplied": true,
  "operatorNote": "Verified invoice INV-104 exists in the accounting records."
}
```

Only the workflow's initiating user can reconcile their run, and the caller must also hold the tenant Owner or Admin role.
