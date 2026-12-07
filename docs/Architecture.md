# BusinessOS Architecture

## What BusinessOS is

BusinessOS is a multi-tenant business operations platform with an AI employee layer. It brings core business records—customers, products, inventory, sales, orders, quotations, purchases, invoices, expenses, projects, tasks, reports, and tenant administration—behind one ASP.NET Core API. Its Angular client is maintained separately in [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI).

The product direction is a supervised one-person-company workspace: specialist AI employees help with business work, while the founder retains control over sensitive and high-impact actions. Do not interpret planned roadmap items as shipped capabilities; see [Product Overview](PRODUCT_OVERVIEW.md) and [Roadmap and Status](ROADMAP_AND_STATUS.md).

## Verified technology baseline

- .NET 10 / ASP.NET Core Web API using Minimal API endpoint groups.
- Clean Architecture-style separation across Domain, Application, Infrastructure, and API projects.
- MediatR and FluentValidation for application use cases that use the request/handler pipeline.
- Entity Framework Core 10 with **Microsoft SQL Server** (Microsoft.EntityFrameworkCore.SqlServer).
- ASP.NET Core Identity, JWT bearer authentication, and permission-based authorization.
- Qdrant for vector storage and semantic retrieval.
- OpenAI-backed chat and embedding services, with a configured LLM client router.
- Serilog for structured logging; SignalR for application notifications.
- Docker Compose for local supporting infrastructure (the root compose file starts Qdrant; SQL Server is configured separately).

## Runtime project responsibilities

| Project | Responsibility |
|---|---|
| BusinessOS.Domain | Business entities, enums, domain concepts, and core rules. |
| BusinessOS.Application | Use-case contracts, DTOs, service interfaces, validation, and MediatR handlers where adopted. |
| BusinessOS.Infrastructure | BusinessOSDbContext, SQL Server EF Core configuration and migrations, Identity implementation, AI/agent runtime, Qdrant, payments, integrations, background services, and concrete service implementations. |
| BusinessOS.API | ASP.NET Core host, Minimal API endpoints, middleware, authentication/authorization, API versioning, health checks, SignalR hubs, and OpenAPI/Scalar. |
| BusinessOS.Persistence | Present in the solution; inspect its current project references before assuming it is the runtime persistence owner. The API currently references Infrastructure, where the active DbContext and provider registration live. |

The Angular UI is not in this repository. It lives in the separate [BusinessOS_UI repository](https://github.com/aliahsan9/BusinessOS_UI).

## High-level architecture

~~~mermaid
flowchart TD
    UI[Angular 19 BusinessOS_UI] -->|HTTPS / SignalR| API[ASP.NET Core 10 API]
    API --> MW[Middleware: auth, tenant, errors, correlation]
    MW --> EP[Versioned Minimal API endpoint groups]
    EP --> APP[Application use cases / MediatR where used]
    APP --> DOM[Domain entities and rules]
    APP --> INF[Infrastructure services]
    INF --> DB[(Microsoft SQL Server)]
    INF --> AI[AI employee and copilot runtime]
    AI --> LLM[OpenAI / configured LLM clients]
    AI --> RAG[RAG and semantic retrieval]
    RAG --> Q[(Qdrant)]
    INF --> BG[Background services and outbox processing]
    API <--> RT[SignalR notifications]
~~~

## Request and data flow

1. The browser calls a versioned API route (business APIs use /api/v1) and sends its bearer token.
2. ASP.NET Core middleware validates the session and resolves the authenticated user's tenant membership. A supplied X-Tenant-ID is checked against the authenticated membership; it is not trusted as an arbitrary tenant selector.
3. Endpoint-level authentication and permission requirements are evaluated.
4. The endpoint invokes an application service or MediatR request, depending on the feature's existing implementation.
5. Application logic validates input and applies business rules.
6. Infrastructure persists relational data through BusinessOSDbContext and EF Core on SQL Server.
7. Where a tracked entity is configured for semantic indexing, the vector outbox interceptor writes an outbox record in the same SQL Server save transaction. A background worker later projects and embeds the content and synchronizes it to Qdrant.
8. The API returns a typed response; notifications may be delivered through SignalR.

## Multi-tenancy and security boundaries

- The authenticated user and tenant membership determine the effective tenant context.
- EF Core global query filters scope configured tenant-owned entities by TenantId and soft-delete state.
- SaveChanges logic assigns tenant IDs to new tenant-owned records and prevents ordinary updates from changing an existing tenant ID.
- Agent tools are checked against both the user's application permissions and the selected employee's tenant-specific tool allowlist.
- The agent risk classifier defaults unknown tools to Critical. Mutating tools require the explicit confirmation path; approval and execution are distinct operations.
- Privileged cross-tenant operations must be explicit, narrowly scoped, audited, and tested. IgnoreQueryFilters is not a routine application query pattern.

These controls are application safeguards. Do not describe EF global query filters as SQL Server row-level security unless database RLS is separately implemented and verified.

## AI employee architecture

The agent path is built around tenant-aware employee profiles, chat/runtime orchestration, planning, persisted workflow runs and steps, tool execution, context/memory services, and audit/observability hooks.

- System employee profiles define default personas.
- A tenant can override supported profile settings such as display name, role title, specialty, language, activation, and allowed tools without editing the shared system profile.
- Tool execution checks the user's permissions and the employee's allowlist server-side.
- Read-only tools can be executed within the applicable permission rules. Mutating tools require explicit confirmation.
- Supported action proposals have a review/decision endpoint and a separate execution endpoint. A decision alone must not be described as executing the action.
- Existing workflows persist run/step status and progress; durable scheduling, generalized inter-agent delegation, and other roadmap capabilities must be treated as planned unless the code proves otherwise.

See [AI Agent](AI-Agent.md), [Agent Tool Permissions](AGENT_TOOL_PERMISSIONS.md), [Sales Agent Approvals](SALES_AGENT_ACTION_APPROVALS.md), and [RAG](RAG.md).

## API contract and observability

- Business API routes are versioned under /api/v1; health probes and SignalR paths are documented separately in [API Versioning](API-Versioning.md).
- OpenAPI and Scalar expose the API contract in development.
- Serilog provides structured logs; correlation and tenant context are added through the request pipeline.
- Entity, RBAC, tenant, and AI audit records are persisted where implemented.
- Health checks cover the relational database and Qdrant.

## Related documents

- [Product Overview](PRODUCT_OVERVIEW.md)
- [Technology Stack](TECHNOLOGY_STACK.md)
- [Database and Multi-Tenancy](Database.md)
- [Request Lifecycle](Request-Lifecycle.md)
- [Agent Workforce](AGENT_WORKFORCE.md)
- [Developer Onboarding](DEVELOPER_ONBOARDING.md)
- [Deployment](Deployment.md)
