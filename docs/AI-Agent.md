# AI Agent Framework — BusinessOS

## Overview

BusinessOS contains an AI assistant and an AI employee runtime that connects natural-language requests to selected business capabilities. The runtime is implemented in the backend; the Angular application provides the user-facing chat, workforce, workflow, and approval experiences.

The model is not a trusted application component. It can suggest tools and arguments, but backend code remains responsible for tenant scope, user permissions, employee tool allowlists, risk classification, validation, and business mutations.

## Main runtime components

| Component | Responsibility |
|---|---|
| AgentEmployeeService | Entry point for AI employee chat and streaming. |
| AgentRuntimeOrchestrator | Coordinates intent parsing, planning, workflow persistence, tool execution, copilot context, memory, and insights. |
| AgentPlanner | Produces structured multi-step plans when a request needs workflow execution. |
| AgentWorkflowService | Persists workflow runs and ordered steps. |
| AgentToolExecutor | Validates selected employee tool access and user permissions before tool execution. |
| AgentToolRiskClassifier | Classifies tool impact and determines whether explicit confirmation is required. |
| SophiaModelToolLoop | Runs model-driven tool interactions in the employee runtime. |
| AgentActionLogger | Records action outcomes and forwards available observability data. |
| AiChatService / copilot services | Existing AI chat, prompt, context, and tool-loop functionality. |

Important source files:
- BusinessOS.Infrastructure/AI/Agents/AgentEmployeeService.cs
- BusinessOS.Infrastructure/AI/Agents/AgentWorkflowService.cs
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentRuntimeOrchestrator.cs
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentToolExecutor.cs
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentToolRiskClassifier.cs
- BusinessOS.Infrastructure/AI/Agents/Runtime/AgentActionLogger.cs
- BusinessOS.API/Endpoints/AgentEndpoints.cs

## Employee profile model

AgentProfile stores a stable key, display name, role title, specialty, system persona prompt, default language, allowed tool list, default status, and activation status. A null TenantId represents a system-wide default profile; a tenant-specific row represents that tenant's override.

Tenant owners/admins can use separate endpoints to:
- activate or deactivate an employee;
- customize display name, role title, specialty, and default language;
- retrieve and update the employee's allowed tool list;
- inspect agent audit history.

The profile-management API intentionally separates editable presentation fields from protected persona and permission data.

## HTTP surface

The agent endpoint group is authenticated and rate-limited. Its routes are under the versioned business API prefix /api/v1.

| Method | Route | Purpose |
|---|---|---|
| POST | /api/v1/agents/chat | Employee chat request |
| POST | /api/v1/agents/chat/stream | Stream progress and final response |
| GET | /api/v1/agents/employees | List effective employee profiles |
| PUT | /api/v1/agents/employees/{agentKey}/activation | Tenant activation override |
| PUT | /api/v1/agents/employees/{agentKey}/configuration | Tenant profile customization |
| GET/PUT | /api/v1/agents/employees/{agentKey}/permissions | Read/update allowed tools |
| GET | /api/v1/agents/audit-history | Tenant agent audit history |
| GET | /api/v1/agents/workflows | List tenant workflow runs |
| GET | /api/v1/agents/workflows/{workflowId} | Read a tenant workflow |
| POST | /api/v1/agents/actions/proposals | Create supported action proposal |
| GET | /api/v1/agents/actions/proposals | List proposals |
| GET | /api/v1/agents/actions/proposals/{proposalId} | Read a proposal |
| POST | /api/v1/agents/actions/proposals/{proposalId}/decision | Approve/reject proposal |
| POST | /api/v1/agents/actions/proposals/{proposalId}/execute | Execute an approved supported action |

See the route implementation and [API Versioning](API-Versioning.md) for the authoritative contract.

## Workflow execution

An AgentWorkflowRun is tenant-scoped and records the initiating user, selected agent key, title, lifecycle status, current step, progress JSON, result summary, error, and timestamps. AgentWorkflowStep records ordered steps and their status.

The runtime can plan and execute multi-step workflows using registered tools. Persisting a workflow record does not, by itself, guarantee scheduled execution, automatic crash recovery, exactly-once side effects, or unrestricted agent-to-agent delegation. Those are separate engineering capabilities and must be documented as implemented only after code and tests establish them.

## Tool authorization

The tool executor enforces two independent checks:
1. The authenticated user's BusinessOS permission allows the tool.
2. The selected employee's effective tenant profile allowlist includes the tool.

Both checks are required. The model cannot grant permissions, change the tenant, or switch the selected employee identity. The checks also apply to retry/search paths.

## Risk and confirmation

The risk classifier categorizes tools as ReadOnly, Low, High, or Critical. Unknown tools default to Critical. The current confirmation guard requires explicit confirmation for every non-read-only tool.

Do not add a tool without:
- registering it in the supported tool catalog;
- implementing backend authorization;
- assigning a risk level;
- validating arguments and tenant-owned references;
- defining idempotency and retry behavior;
- adding tests for allowed and denied execution.

## Sales Agent follow-up proposal

The currently documented proposal type is SendCustomerFollowUp. It is not a general-purpose messaging connector.

1. A proposal is created and stored as an AgentWorkflowRun in AwaitingApproval.
2. A permitted Owner/Admin/Manager reviews and approves or rejects it.
3. Approval changes the state to Approved but does not send an email.
4. The separate execute endpoint rechecks the tenant's Sales Agent capability, role, proposal state, customer ownership/activity, and email validity.
5. The API claims the proposal for a single execution attempt, records audit events, and invokes the configured email service.
6. If delivery fails or email is not configured, the proposal is marked failed. Automatic SMTP retry is deliberately disabled to avoid duplicate sends.

This lifecycle is specific to the supported proposal action. Do not infer that WhatsApp, SMS, social publishing, refunds, or all agent write operations are available.

## Context, memory, RAG, and language

The runtime can use conversation memory, page context, structured business data, and RAG retrieval to ground responses. Qdrant is the vector index; SQL Server is the source of truth. Supported employee language defaults include English, Urdu, Roman Urdu, and Arabic. See:
- [RAG](RAG.md)
- [Prompt Pipeline](Prompt-Pipeline.md)
- [Vector Search](Vector-Search.md)
- [Navla Language and Voice](Sophia-Language.md)

## Security and contributor checklist

- Derive tenant context from authenticated server state and validated membership.
- Do not rely on prompt instructions or frontend guards for authorization.
- Keep employee tool allowlists and user RBAC checks independent.
- Fail closed for unknown tools.
- Treat all non-read-only actions as requiring explicit confirmation.
- Use explicit tenant filters when a privileged operation bypasses global filters.
- Never log secrets, access tokens, private customer data, or full sensitive prompts.
- Add tenant isolation, authorization, invalid-argument, retry, and side-effect tests.
