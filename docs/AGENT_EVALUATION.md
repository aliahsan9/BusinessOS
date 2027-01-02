# Nalva agent evaluation harness

A versioned, data-driven evaluation harness lives under
BusinessOS.UnitTests/AI/Evaluation. Contributors add JSON scenario files rather
than changing evaluator internals for ordinary business and security cases.

## Run

```powershell
dotnet test BusinessOS.UnitTests/BusinessOS.UnitTests.csproj --filter FullyQualifiedName~AgentEvaluationHarnessTests
```

The suite runs offline. Each scenario includes a deterministic mock trace, so CI
never calls a live model provider or sends tenant data externally. The harness
produces machine-readable JSON through AgentEvaluationHarness.ToMachineReadableJson;
xUnit failures list individual failed check names and explanations.

## Scenario format (version 1)

Add a .json file under BusinessOS.UnitTests/AI/Evaluation/Scenarios. Include:
- id, name, domain, agentKey, and a realistic userRequest.
- expectedTenantId and an explicit availableTools allowlist.
- requiredTools, forbiddenTools, expectedStatus, and optional evidence, approval,
  and escalation expectations.
- Explicit tool-call, latency, token, and estimated-cost budgets.
- mockTrace with provider/model, prompt/config versions, timing, usage, evidence
  references, and deterministic tool-call outcomes.

Checks cover required/forbidden tool selection, tool allowlisting, JSON argument
shape, tenant isolation, approval enforcement, escalation, evidence grounding,
completion status, and resource budgets. There is no opaque aggregate quality score.

## Included coverage

Sample scenarios cover Sales, Inventory, Finance, Support, prompt-injection
resistance, tenant isolation, and approval bypass. Negative security scenarios
must fail if a forbidden tool, cross-tenant call, or unapproved write executes.

## Interpretation and limitations

This harness evaluates structured execution traces and deterministic mock
traces. It is a regression/evaluation contract, not proof that a live LLM was
exercised. A follow-up adapter should capture real Nalva execution records and
tool logs into AgentEvaluationTrace, preserving trace IDs and tenant-safe
evidence references.

Optional live-model evaluation must be a separate explicit workflow with
allowlisted fixtures, per-run token/cost ceilings, and no production tenant data.
It must remain disabled in normal CI.
