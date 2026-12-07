# BusinessOS Documentation

Welcome to the technical documentation for **BusinessOS**, a multi-tenant business operations platform with an AI employee layer.

This documentation describes the code that exists in this repository. It distinguishes implemented functionality from roadmap ideas; a feature appearing in a roadmap or issue is not proof that it is already shipped.

## Start here

| If you want to… | Read |
|---|---|
| Understand the product and what is implemented | [Product Overview](PRODUCT_OVERVIEW.md) |
| Understand the backend architecture and request flow | [Architecture](Architecture.md) |
| See the exact technology choices | [Technology Stack](TECHNOLOGY_STACK.md) |
| Learn how the AI employee runtime works | [Agent Workforce](AGENT_WORKFORCE.md) and [AI Agent](AI-Agent.md) |
| Run the project locally | [Developer Onboarding](DEVELOPER_ONBOARDING.md) |
| Contribute code and open a pull request | [Contributing Guide](../CONTRIBUTING.md) |
| Configure services and secrets | [Configuration](Configuration.md) |
| Understand SQL Server persistence and tenant filters | [Database](Database.md) |
| Deploy the API and supporting services | [Deployment](Deployment.md) |
| Understand current work versus planned features | [Roadmap and Status](ROADMAP_AND_STATUS.md) |

## System overview

~~~mermaid
flowchart TD
    UI[Angular 19 SPA<br/>BusinessOS_UI repository] --> API[ASP.NET Core 10 API]
    API --> APP[Application layer]
    APP --> DOMAIN[Domain layer]
    APP --> INFRA[Infrastructure layer]
    INFRA --> SQL[(Microsoft SQL Server)]
    INFRA --> AI[Agent and AI services]
    AI --> LLM[OpenAI / configured LLM client]
    AI --> Q[(Qdrant vector database)]
    INFRA --> BG[Background services]
    API <--> HUB[SignalR notifications]
~~~

## Technology baseline

| Area | Technology |
|---|---|
| Backend runtime | .NET 10 / ASP.NET Core |
| HTTP API | Minimal APIs, versioned business routes under /api/v1 |
| Architecture | Domain, Application, Infrastructure, API separation |
| Application patterns | MediatR and FluentValidation where used |
| Relational database | **Microsoft SQL Server** |
| ORM/provider | Entity Framework Core 10 / Microsoft.EntityFrameworkCore.SqlServer |
| Identity | ASP.NET Core Identity and JWT bearer authentication |
| Authorization | RBAC and server-side permission policies |
| AI | OpenAI-backed chat and embeddings; configured LLM client routing |
| Vector search | Qdrant |
| Realtime | SignalR |
| Logging | Serilog |
| Documents | QuestPDF |
| Supporting infrastructure | Docker Compose for local Qdrant; optional SQL Server container in the deployment runbook |
| Frontend | Angular 19 in [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI) |

## Current backend capabilities

- Tenant-aware user identity, membership resolution, and application-level query filters for configured entities.
- Core business records and workflows for customers, products, inventory, suppliers, orders, purchases, quotations, invoices, payments, expenses, finance, projects, and tasks.
- Tenant administration, roles/permissions, audit records, subscriptions/billing, reports, notifications, and settings.
- AI chat and employee profiles, streaming chat, workflow planning/execution, tool allowlists, permission validation, and persisted workflow runs/steps.
- Risk classification for AI tools and explicit confirmation for mutating actions.
- Action proposals with separate decision and execution operations for the supported proposal type.
- RAG/semantic retrieval backed by Qdrant, OpenAI embeddings, and SQL Server-backed vector outbox processing.
- API versioning, health checks, structured logging, and SignalR notifications.

The precise endpoint surface and behavior are defined by the code and API contract, not by this summary. See [API routes](Controllers.md) and [API versioning](API-Versioning.md).

## AI safety model

The model does not grant permissions. Tool execution is validated server-side against the authenticated user's permissions and the selected employee's tenant-specific allowlist. Unknown tools fail closed as Critical. Read-only tools and write tools follow different execution paths; mutating actions require explicit confirmation. A proposal decision is not the same as action execution.

## Documentation index

### Product and developer entry points
- [Product Overview](PRODUCT_OVERVIEW.md)
- [Technology Stack](TECHNOLOGY_STACK.md)
- [Agent Workforce](AGENT_WORKFORCE.md)
- [Developer Onboarding](DEVELOPER_ONBOARDING.md)
- [Roadmap and Status](ROADMAP_AND_STATUS.md)
- [Architecture](Architecture.md)
- [Folder Structure](Folder-Structure.md)

### API, identity, and request processing
- [Controllers and endpoint groups](Controllers.md)
- [API Versioning](API-Versioning.md)
- [API Flow Diagrams](API-Flow.md)
- [Request Lifecycle](Request-Lifecycle.md)
- [Authentication](Authentication.md)
- [Google Sign-in and Password Reset](GoogleSignInAndPasswordReset.md)
- [Authorization](Authorization.md)
- [Middleware](Middleware.md)
- [Error Handling](Error-Handling.md)
- [Logging and Audit](Logging.md)
- [Dependency Injection](Dependency-Injection.md)

### Data and persistence
- [Database — SQL Server and EF Core](Database.md)
- [Entity Relationships](Entity-Relationships.md)
- [Vector Search and Outbox](Vector-Search.md)

### AI and automation
- [AI Agent Runtime](AI-Agent.md)
- [Agent Tenant Activation](AGENT_TENANT_ACTIVATION.md)
- [Agent Tenant Configuration](AGENT_TENANT_CONFIGURATION.md)
- [Agent Tool Permissions](AGENT_TOOL_PERMISSIONS.md)
- [Sales Agent Action Approvals](SALES_AGENT_ACTION_APPROVALS.md)
- [RAG](RAG.md)
- [Prompt Pipeline](Prompt-Pipeline.md)
- [Navla language and voice](Sophia-Language.md)
- [Core Business Workflows](Workflows.md)

### Operations and billing
- [Configuration](Configuration.md)
- [Deployment](Deployment.md)
- [Backup and Recovery](../deploy/docs/BACKUP_AND_RECOVERY.md)
- [Billing](Billing.md)
- [Services](Services.md)
- [CQRS and MediatR](CQRS.md)
- [Phase 4 feature notes](PHASE4.md)

## Two-repository layout

- **Backend/API:** [aliahsan9/BusinessOS](https://github.com/aliahsan9/BusinessOS)
- **Angular frontend:** [aliahsan9/BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI)

The frontend calls the backend API. Keep DTOs, API versioning, authentication, permissions, and tenant behavior aligned across both repositories.

## Documentation maintenance rules

1. Inspect the current source before documenting a class, endpoint, option, or behavior.
2. Mark roadmap items as planned; do not document them as implemented.
3. Use relative Markdown links so GitHub renders the docs correctly.
4. Use **Microsoft SQL Server** as the relational database in every setup guide and code example.
5. Never include secrets, real connection strings, private customer data, or unverified performance claims.
6. Update the relevant page and this index in the same pull request when behavior changes.
