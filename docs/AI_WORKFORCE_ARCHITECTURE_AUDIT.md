# BusinessOS AI Workforce — Architecture Audit and Delivery Roadmap

**Audit snapshot:** 27 December 2026  
**Repositories reviewed:** `aliahsan9/BusinessOS` (`master`) and `aliahsan9/BusinessOS_UI` (`main`)  
**Purpose:** Record what exists in the current implementation, where the product is only partially complete, and the recommended order for completing the one-person-company operating system.

This is a codebase audit, not a production certification. External credentials, deployed infrastructure, production tenant data, and third-party provider behaviour were not available for inspection.

## 1. Executive assessment

BusinessOS already contains a substantial business application and two related AI execution surfaces:

1. The established assistant/agent runtime exposed through the `/agents` API.
2. The newer Nalva workforce runtime exposed through the `/nalva` API and the Angular `/nalva` workspace.

The newer workforce is not a set of decorative chatbot personas. It has tenant-owned agent records, an agent catalog, an execution engine, a permission-aware tool gateway, queued tasks, workflow definitions/runs, approval records, knowledge and memory records, and execution usage records. The frontend already has workforce, marketplace, command centre, specialist workspaces, tasks, workflows/automation, approvals, knowledge, integrations, and settings routes.

The main product risk is therefore not a missing agent-card UI. It is the gap between a working execution foundation and a dependable, explainable, recoverable company operating system. Several end-to-end business capabilities still depend on which tools and external integrations are actually registered and enabled. The existence of an agent definition or workspace must not be treated as proof that every responsibility in its description is operational.

**Recommendation:** preserve and strengthen the current modular monolith and the existing tool/service boundaries. Do not introduce a second agent framework or microservice estate before the execution, policy, recovery, and evaluation contracts are complete.

## 2. Current architecture map

### Backend

- **HTTP surface:** Minimal API endpoint groups, including the Nalva workforce endpoints and the separate established agent endpoints.
- **Application boundary:** typed Nalva requests/responses and service interfaces in `BusinessOS.Application/Features/Nalva`.
- **Domain persistence:** tenant-owned entities such as `NalvaCompanyAgent`, `NalvaTask`, `NalvaExecution`, `NalvaApproval`, `NalvaWorkflowDefinition`, `NalvaWorkflowRun`, `NalvaKnowledgeSource`, `NalvaMemoryRecord`, and `NalvaCompanySettings`.
- **Execution:** `NalvaExecutionEngine` plans and runs tool steps, records execution outcomes, applies limits, and coordinates approval-required work.
- **Tool boundary:** `NalvaToolGateway` and the tool catalog provide an allowlisted application boundary rather than exposing arbitrary application services to the model.
- **Workforce service:** `NalvaWorkforceService` owns agent activation/configuration, tasks, approvals, workflows, knowledge, memory, and settings.
- **Background work:** the task processor and event/outbox components provide asynchronous task and event processing.
- **Data/AI infrastructure:** EF Core and SQL Server persist business/workforce data; the existing model and Qdrant/RAG infrastructure provide model calls and knowledge retrieval.

### Frontend

The Angular app is a lazy-loaded standalone-component application. Its Nalva routes include the overview, workforce, command centre, marketplace, agent detail, procurement, finance, executive intelligence, tasks, workflows, workflow builder, automation, marketing workspace, integrations, approvals, support, sales, and knowledge areas. Core services call the BusinessOS API; route guards provide the UI permission experience. Server-side authorization remains authoritative.

### Important architectural boundary

The `/agents` and `/nalva` systems are distinct execution surfaces with overlapping product concepts. The legacy runtime has employee profiles, tool permissions, risk classification, proposals, and workflow records. The newer Nalva runtime has its own catalog, task queue, execution/approval records, and workforce UI. They should not be silently treated as one engine. Before extending either system, decide whether a capability belongs in Nalva, in the established assistant, or in a shared application/tool service. Avoid building a third orchestration path.

## 3. Capability status

| Capability | Current assessment | Evidence and remaining work |
|---|---|---|
| Agent catalog and lifecycle | **Foundation implemented** | Built-in definitions can be activated, deactivated, configured, and represented as tenant-owned agent records. Continue checking that each catalog role maps to genuine tools and data, not just descriptive instructions. |
| Employee-specific tools | **Foundation implemented** | Agents have tool allowlists and the backend gateway validates registered tools and permissions. Keep registration typed, validated, tenant-scoped, and fail-closed. |
| Business data access | **Partial / capability-dependent** | Existing business services and tool registrations provide real data access for supported operations. Audit every agent responsibility against an actual registered tool and application service; do not claim unsupported lead, campaign, ticket, HR, or accounting actions are complete. |
| Agent execution | **Foundation implemented** | Plans and tool calls execute through the backend engine with execution records, bounded tool calls, model/token limits, timeouts, and concurrency controls. Continue strengthening provider-failure recovery and evidence for each claimed outcome. |
| Multi-agent coordination | **Partial** | Parent/child task and execution metadata, delegation depth limits, and workflow steps exist. The workforce-board DTO currently returns an empty collaboration-workflow collection, so the frontend cannot rely on that field as real collaboration data. Add bounded, persisted orchestration states and handoff evidence before marketing general delegation as complete. |
| Human approval | **Foundation implemented** | The Nalva runtime persists approvals and separates proposed actions from execution. Continue verifying parameter binding, expiry, replay protection, authorization rechecks, and all external/financial write paths. |
| Autonomy policy | **Partial** | Agent/company autonomy levels exist, but they do not yet represent a complete, clearly specified policy matrix for read, draft, internal write, external write, and financial commitment. A numeric level alone is not a reliable policy model. |
| Emergency stop | **Implementation delivered in companion PR** | Backend PR #84 adds an audited Nalva workforce stop, queue pausing, persisted cancellation checks, and approval protection. UI PR #37 exposes the setting. These PRs are open and must be merged backend-first; they do not disable the separate legacy `/agents` runtime or reverse external requests already in progress. |
| Tasks and retries | **Partial** | Task state, claim tokens, attempts, pause/resume/retry, and dead-letter concepts exist. Verify crash recovery, lease expiry, duplicate delivery, idempotent effects, and process restart behaviour with SQL Server-backed integration tests. |
| Workflow automation | **Partial** | Workflow definitions/runs, manual and event/scheduled trigger fields, and event dispatch infrastructure exist. Validate scheduler durability, time-zone/DST behaviour, missed-run policy, concurrent dispatch, and event deduplication. |
| Memory and knowledge retrieval | **Foundation implemented** | Tenant knowledge and agent memory records plus the existing RAG infrastructure are present. Improve provenance, source freshness, deletion propagation, retrieval authorization, and prompt-injection isolation for retrieved material. |
| Observability and cost | **Partial** | Executions record tool logs, model, token counts, duration, and estimated cost. Add correlated spans/events per model call, tool, handoff, approval, and external request; distinguish measured provider cost from estimates and make tenant attribution queryable. |
| Frontend owner experience | **Foundation implemented** | Workforce/agent/command/approval/task/workflow/settings pages exist. Complete each screen against real API states, permission variants, empty/error/loading states, and accessible confirmation patterns. |
| Evaluation and simulation | **Needs expansion** | Deterministic backend and frontend tests exist, but the product still needs repeatable scenario evaluations for agent correctness, tool selection, authorization, injection resistance, cost, and business outcomes. |
| External integrations | **Partial / credential-dependent** | Integration surfaces exist, but each connector needs an explicit support matrix, credential lifecycle, scoped permissions, webhook validation, rate limits, retries, and a no-credential test double. |

## 4. Security and trust findings

### Existing safeguards to preserve

- Tenant identity is derived and checked in backend request/application context; the frontend's tenant header must never be the source of authorization.
- Workforce entities are tenant-owned and use the existing tenant-aware EF Core infrastructure.
- Agent activation and execution are separate operations; an agent must be activated for the current tenant.
- A model-selected tool is constrained by the server-side tool catalog and the agent's configured allowlist.
- Tool execution checks the user's required BusinessOS permissions.
- Tool risk classification is fail-closed for unknown tools; the legacy runtime also requires explicit confirmation for non-read-only actions.
- The newer runtime has execution bounds such as tool-call, delegation-depth, concurrency, timeout, and usage limits.
- Approval is a state in the application, not a substitute for permission checks at execution time.

### Gaps requiring explicit verification

1. Apply tenant-isolation tests to every new workforce query, task/approval lookup, background worker, event, cache key, and integration callback—not only the most common endpoints.
2. Bind every approval to an immutable action/tool/arguments snapshot and reject stale or modified proposals. Recheck actor permissions and agent policy immediately before execution.
3. Define autonomy as named policy capabilities, for example `Read`, `Draft`, `InternalWrite`, `ExternalAction`, and `FinancialCommitment`, rather than relying on undocumented numeric interpretations.
4. Treat retrieved documents, customer messages, web pages, and connector responses as untrusted data. They may inform answers but must not grant tools or permissions.
5. Prevent arbitrary model-generated SQL. Analytics must use approved, parameterized, tenant-scoped query services.
6. Ensure provider secrets are stored server-side and never included in prompts, browser configuration, logs, traces, or tool output.
7. A cancellation signal cannot roll back an external request already accepted by a provider. Report this limit honestly and make outbound operations idempotent where the provider supports it.

7. The frontend clean-install CI run reported **83 npm dependency advisories** in the lockfile (4 low, 32 moderate, 40 high, 7 critical). This is an advisory count, not a determination that all findings are exploitable in production. Triage with `npm audit --json`, map direct versus transitive dependencies, review fix availability and semver impact, then update dependencies in a dedicated PR. Do not apply a blanket `npm audit fix --force` as part of unrelated workforce work.

## 5. Prioritized implementation roadmap

The order below aims to reduce the risk of businesses relying on automation before it can be controlled and recovered.

### P0 — Trust and execution policy

**Related issue: #43 — autonomy policies and emergency stop**

- Merge backend PR #84, then frontend PR #37.
- Complete the autonomy policy matrix and make the policy decision enforceable in the tool gateway, not in prompts or UI state.
- Add an immutable approval action snapshot, expiry, replay protection, and policy revalidation at execution.
- Show owners why an approval is requested, the exact proposed effect, the affected business record, and the execution result.
- Add cross-tenant denial tests for direct runs, tasks, approvals, workflows, and background jobs.

**Related issue: #42 — secure agent handoff**

- Define a typed delegation contract: parent execution, child objective, permitted agent, permitted tools, inherited actor, tenant scope, depth, budget, deadline, and cancellation.
- Enforce maximum child count, total tool calls, depth, wall-clock duration, and spend across the complete parent workflow.
- Persist handoff state and outputs; prevent cycles and uncontrolled agent-to-agent loops.
- Keep specialist agents unable to broaden the initiating user's or tenant's permissions.

### P1 — Recovery and automation reliability

**Related issue: #44 — durable resume**

- Treat task claims as leases with expiry and a recovery policy.
- Recover work after worker or process restart without duplicating completed side effects.
- Persist step/tool idempotency keys and distinguish retryable provider errors from permanent validation/authorization failures.
- Define cancellation semantics for queued, running, approval-waiting, and provider-in-flight work.
- Add SQL Server integration tests for concurrent workers, lease expiry, duplicate delivery, and restart recovery.

**Related issue: #41 — scheduled and event-driven execution**

- Make scheduler dispatch durable and idempotent.
- Define missed-run handling, time zones/DST, overlapping runs, event deduplication, backoff, and dead-letter inspection.
- Keep automation templates understandable to non-technical owners and show the next scheduled run and last result.
- Add deterministic tests using a controllable clock; do not require a paid external API.

### P1 — Evidence, evaluation, and knowledge quality

**Related issue: #46 — tracing, observability, and cost attribution**

- Add a correlation/trace model spanning command, workflow, execution, model call, tool call, handoff, approval, and connector request.
- Record model/provider/version, token counts, latency, retries, failure class, and cost source (measured or estimated).
- Expose business-safe activity timelines; never expose hidden chain-of-thought.
- Add tenant-level budget enforcement before dispatch and during long workflows.

**Related issue: #47 — knowledge provenance**

- Record source type, owner, source URI/reference, version/hash, created/updated time, ingestion status, and deletion state.
- Enforce permission-aware retrieval and source freshness.
- Test prompt-injection content in documents and customer messages; retrieved content must never alter tool authorization.

**Related issue: #45 — agent simulation and evaluation**

- Build a deterministic test harness with fake model and connector providers.
- Maintain representative scenarios for each supported agent and business type.
- Evaluate answer grounding, tool selection, policy decisions, approval correctness, task completion, failure recovery, latency, and cost.
- Use regression thresholds before changing prompts, tools, or models.

### P2 — Complete end-to-end business capabilities

**Related issue: #48 — lead-to-cash workflow**

- Implement an end-to-end path using existing CRM, quotation, order, invoice, payment, and customer records where available.
- Define the exact boundary between draft preparation and approved external/financial actions.
- Verify every status transition and record linkage in SQL Server integration tests.

**Related issue: #49 — external connectors**

- Prioritize connectors from actual customer demand.
- Give each connector least-privilege scopes, server-side credential storage, webhook signature validation, quotas, retry and idempotency support, and a deterministic test fake.
- Treat unavailable credentials/providers as an explicit disabled capability, not a simulated success.

**Frontend product completion**

- Replace placeholder/empty collaboration data with real persisted workflow state or remove the unsupported UI expectation.
- Show each task's current status, assigned agent, dependencies, approvals, retryability, and outcome.
- Provide a unified activity timeline without mixing legacy assistant events and Nalva workforce events unless they share a documented event contract.
- Make agent setup business-language-first: explain the result the agent can produce, the data it can read, the actions it can draft, and the actions needing approval.

## 6. Cross-repository delivery protocol

For each milestone:

1. Create a narrowly scoped feature branch in the repository that owns the change.
2. Update API contracts and frontend models together when the user-facing contract changes.
3. Reuse existing application services; do not expose unrestricted database or service access to the model.
4. Add unit, integration, tenant-isolation, and frontend tests appropriate to the change.
5. Run restore, full build, unit tests, integration tests, frontend unit tests, and production build in CI.
6. Review the diff for data leakage, stale approvals, duplicate side effects, cancellation gaps, and ungrounded success messages.
7. Update this roadmap with what is actually implemented and tested.
8. Open a PR with exact test evidence. Do not merge without the project owner's permission.

## 7. Verification baseline for the current emergency-stop delivery

The companion PRs are the first code delivery from this audit, not completion of the full AI workforce mission:

- Backend PR: https://github.com/aliahsan9/BusinessOS/pull/84
- Frontend PR: https://github.com/aliahsan9/BusinessOS_UI/pull/37
- Backend CI: full solution build passed; 708 unit tests passed, 1 skipped, 0 failed; 149 integration tests passed, 0 failed.
- Frontend CI: 229 unit tests passed; production build passed.
- Merge order: backend first, then frontend.
- Both PRs remain reviewable and unmerged. The emergency stop covers the Nalva workforce runtime only; it cannot roll back a third-party request already in progress and does not switch off the separate legacy `/agents` runtime.

## 8. Definition of completion for the wider mission

Do not mark the AI workforce complete because ten cards exist or a model returns a plausible narrative. The wider mission is complete only when supported agents can retrieve verified tenant data, execute permitted operations through typed tools, stop for required approval, recover safely after failure/restart, explain completed work with execution evidence, and pass cross-tenant and end-to-end tests without paid API credentials in the deterministic test suite.

The implementation should be considered production-ready only after the above capabilities have been tested in a staging environment with representative business workflows, operational alerts, backup/recovery procedures, and explicit external-integration credentials.
