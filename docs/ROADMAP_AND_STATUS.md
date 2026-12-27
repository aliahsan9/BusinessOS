# Roadmap and Implementation Status

This document separates capabilities visible in the current code from roadmap work. GitHub issues describe desired work and do not imply implementation is complete.

## Current implementation areas

- Multi-tenant identity and tenant membership resolution.
- ASP.NET Core Identity and JWT bearer authentication.
- Role/permission authorization and tenant-scoped business data access.
- Core ERP records for customers, suppliers, products, categories, inventory, stock transactions, purchases, quotations, orders, invoices, payments, expenses, and finance.
- Projects, tasks, reports, activities, notifications, settings, subscriptions, and audit records.
- AI assistant and employee personas with chat and streaming.
- Tenant-specific agent activation, profile configuration, and allowed-tool configuration.
- Agent planning and multi-step workflow run/step persistence.
- Server-side tool permission checks, risk classification, and confirmation guard for mutating tools.
- A supported Sales Agent follow-up proposal flow with separate decision and execution endpoints.
- RAG and Qdrant semantic search with SQL Server-backed vector outbox synchronization.
- API versioning, Scalar/OpenAPI, SignalR, Serilog, and health checks.

Use the actual source and tests as the authority for exact behavior and route availability.

## Planned one-person-company capabilities

The following areas are represented in the GitHub roadmap and should be treated as planned or in progress until their issues are implemented, reviewed, and tested:

| Capability | Backend issue(s) | Frontend issue(s) |
|---|---|---|
| Scheduled and event-triggered agent execution | [#41](https://github.com/aliahsan9/BusinessOS/issues/41) | — |
| Secure multi-agent delegation | [#42](https://github.com/aliahsan9/BusinessOS/issues/42), [#55](https://github.com/aliahsan9/BusinessOS/issues/55) | — |
| Autonomy policies and emergency stop | [#43](https://github.com/aliahsan9/BusinessOS/issues/43) | [#27](https://github.com/aliahsan9/BusinessOS_UI/issues/27) |
| Durable workflow recovery and evaluation | [#44](https://github.com/aliahsan9/BusinessOS/issues/44), [#45](https://github.com/aliahsan9/BusinessOS/issues/45) | — |
| Observability, incident response, cost attribution | [#46](https://github.com/aliahsan9/BusinessOS/issues/46), [#58](https://github.com/aliahsan9/BusinessOS/issues/58) | [#20](https://github.com/aliahsan9/BusinessOS_UI/issues/20) |
| Tenant-safe knowledge provenance | [#47](https://github.com/aliahsan9/BusinessOS/issues/47) | — |
| Lead-to-cash and lead CRM | [#48](https://github.com/aliahsan9/BusinessOS/issues/48), [#64](https://github.com/aliahsan9/BusinessOS/issues/64) | [#21](https://github.com/aliahsan9/BusinessOS_UI/issues/21) |
| External service connectors | [#49](https://github.com/aliahsan9/BusinessOS/issues/49) | [#23](https://github.com/aliahsan9/BusinessOS_UI/issues/23) |
| Founder command center | [#50](https://github.com/aliahsan9/BusinessOS/issues/50) | [#20](https://github.com/aliahsan9/BusinessOS_UI/issues/20) |
| Finance reconciliation and receivables | [#51](https://github.com/aliahsan9/BusinessOS/issues/51), [#69](https://github.com/aliahsan9/BusinessOS/issues/69) | [#26](https://github.com/aliahsan9/BusinessOS_UI/issues/26) |
| Visual workflow builder and templates | [#52](https://github.com/aliahsan9/BusinessOS/issues/52), [#56](https://github.com/aliahsan9/BusinessOS/issues/56) | — |
| Model routing and skills SDK | [#53](https://github.com/aliahsan9/BusinessOS/issues/53), [#54](https://github.com/aliahsan9/BusinessOS/issues/54) | — |
| Support case management | [#65](https://github.com/aliahsan9/BusinessOS/issues/65) | [#22](https://github.com/aliahsan9/BusinessOS_UI/issues/22) |
| Marketing campaign persistence | [#66](https://github.com/aliahsan9/BusinessOS/issues/66) | [#23](https://github.com/aliahsan9/BusinessOS_UI/issues/23) |
| Project delivery workspace | [#67](https://github.com/aliahsan9/BusinessOS/issues/67) | [#24](https://github.com/aliahsan9/BusinessOS_UI/issues/24) |
| Fulfilment, returns, and refunds | [#68](https://github.com/aliahsan9/BusinessOS/issues/68) | [#25](https://github.com/aliahsan9/BusinessOS_UI/issues/25) |
| Business calendar | [#70](https://github.com/aliahsan9/BusinessOS/issues/70) | [#30](https://github.com/aliahsan9/BusinessOS_UI/issues/30) |
| Mobile-first founder workspace and global search | — | [#28](https://github.com/aliahsan9/BusinessOS_UI/issues/28), [#29](https://github.com/aliahsan9/BusinessOS_UI/issues/29) |

## Recommended delivery order

1. Agent safety, scheduling, delegation, durable execution, and evaluations.
2. Revenue workflows: lead CRM, connectors, and lead-to-cash.
3. Delivery and support workflows.
4. Finance and receivables.
5. Founder command center, calendar, mobile experience, and search.

**Autonomy/emergency-stop status:** a Nalva workforce emergency stop is now available through company AI settings. It blocks new `/nalva` runs, pauses queued workforce tasks, requests cancellation for running executions, and stops later tool calls at execution boundaries. It does not disable the separate legacy `/agents` runtime. Per-agent autonomy modes, transaction-specific policy limits, and interruption of a provider call already in progress remain planned work under #43.

## Definition of implemented

A roadmap item should only be moved to implemented after:
- backend/frontend code is merged where applicable;
- migrations and API contracts are reviewed;
- tenant isolation and server-side authorization are tested;
- unit/integration/E2E tests pass;
- operational behavior and failure handling are documented;
- the documentation status is updated to match the merged code.
