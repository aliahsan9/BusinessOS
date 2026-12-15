# BusinessOS

**A multi-tenant business operating system with an AI-powered workforce.**

BusinessOS brings core business operations into one workspace: customers, products, inventory, sales, procurement, invoicing, finance, and operational insights. Its AI capabilities connect natural-language interactions with application tools and business knowledge through retrieval-augmented generation (RAG).

The platform is built as a .NET 10 backend and a separate Angular 19 frontend. It is designed around tenant-aware data access, application-level authorization, and modular business capabilities.

> This repository contains the ASP.NET Core backend and supporting services. The Angular application lives in [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI).

---

## Project at a glance

| Area | Technology |
|---|---|
| Backend API | ASP.NET Core, .NET 10, Minimal APIs |
| Frontend | Angular 19, TypeScript, Bootstrap, SCSS |
| Architecture | Clean Architecture, domain-oriented modules, CQRS/MediatR where used |
| Relational database | Microsoft SQL Server |
| Data access | Entity Framework Core 10 |
| Identity | ASP.NET Core Identity, JWT bearer authentication |
| Authorization | Roles, permissions, policy-based authorization |
| AI | OpenAI integrations and tool-enabled assistant workflows |
| Retrieval | Embeddings and Qdrant vector search |
| Realtime | ASP.NET Core SignalR |
| Logging | Serilog |
| Validation | FluentValidation and application-level validation |
| Tests | .NET unit and integration test projects |
| Local infrastructure | Docker Compose, PowerShell setup scripts |

The active EF Core context and SQL Server provider are in BusinessOS.Infrastructure. A BusinessOS.Persistence project is also present in the solution; consult the implementation and dependency-injection registration before assuming it owns the runtime database context.

---

## What BusinessOS includes

### Business operations

- **Customers and CRM** — maintain customer records and business relationships.
- **Products and inventory** — manage product information, stock levels, and inventory operations.
- **Sales and orders** — support sales and order workflows.
- **Procurement and suppliers** — organize purchasing and supplier information.
- **Invoices and finance** — manage invoices, payments, expenses, and financial records.
- **Business insights** — surface operational information from persisted application data.
- **Workforce and administration** — manage tenant workspaces, users, roles, and permissions.

### AI-assisted workflows

BusinessOS is designed to connect an assistant to real application capabilities rather than treating an LLM response as an authoritative business operation.

The AI-related components include:

- Tool-oriented assistant workflows.
- Retrieval-Augmented Generation (RAG).
- Embedding-based semantic retrieval through Qdrant.
- Context-aware responses grounded in available business information.
- Optional external AI services, which require valid configuration and credentials.

AI output does not replace backend authorization, validation, tenant isolation, or domain rules. Those remain enforced by the application.

### Multi-tenant foundations

- Authenticated tenant context.
- Tenant-aware entities and persistence conventions.
- Entity Framework Core query filters where configured.
- Role- and permission-based authorization.
- Audit and structured application logging.

Tenant identifiers supplied by a browser must never be treated as proof of authorization. Backend code must derive and validate tenant ownership from the authenticated request context.

### Marketing module

The feature/marketing-module branch adds a tenant-scoped Marketing API and SQL Server persistence for brand profiles, campaigns, content workflows, publishing schedules, research records, and policies.

The module is exposed under /api/v1/marketing. Its current publishing jobs represent local schedules; they do not mean that a social platform has published the content. Provider publishing, external engagement metrics, and Marketing asset integration remain unavailable until their respective integrations are implemented.

See [Marketing module documentation](docs/Marketing.md). This section describes the feature branch and should not be read as a statement that the module is already present on main.

---

## Architecture

BusinessOS uses Clean Architecture principles to separate HTTP delivery, application workflows, domain concepts, and infrastructure implementations. Existing workflows use MediatR/CQRS where appropriate; the codebase does not require every feature to use that pattern.

~~~mermaid
flowchart TD
    Client[Angular Web Client] -->|HTTPS / REST / SignalR| API[BusinessOS.API]
    API --> Middleware[Authentication, tenant context, errors, rate limits]
    Middleware --> Endpoints[Versioned Minimal API endpoints]
    Endpoints --> App[BusinessOS.Application]
    App --> Domain[BusinessOS.Domain]
    App -. interfaces .-> Infra[BusinessOS.Infrastructure]
    API -->|Dependency injection| Infra
    Infra --> EF[Entity Framework Core]
    EF --> SQL[(Microsoft SQL Server)]
    Infra --> Qdrant[(Qdrant)]
    Infra --> ExternalAI[External AI services]
~~~

### Main solution projects

| Project | Responsibility |
|---|---|
| BusinessOS.API | Minimal API endpoints, middleware, authentication configuration, API versioning, SignalR hubs |
| BusinessOS.Application | Application workflows, use cases, validation, and abstractions |
| BusinessOS.Domain | Domain entities, rules, and shared domain concepts |
| BusinessOS.Infrastructure | EF Core SQL Server context, persistence configurations, identity and infrastructure implementations |
| BusinessOS.Persistence | Additional persistence project in the solution; check current registrations before using it |
| BusinessOS.UnitTests | Unit tests |
| BusinessOS.IntegrationTests | Integration tests |

The Angular frontend is maintained separately in [aliahsan9/BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI).

---

## Repositories

- **Backend/API:** [aliahsan9/BusinessOS](https://github.com/aliahsan9/BusinessOS)
- **Frontend:** [aliahsan9/BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI)

For a full-stack local environment, clone both repositories next to each other when using the containerized frontend build workflow.

---

## Getting started on Windows

The repository provides two local development workflows. Read [deploy/README.md](deploy/README.md) before starting, especially if you already have a local SQL Server database. The scripts are designed to keep the Docker development database separate from the existing Windows SQL Server database.

### Prerequisites

- Windows 10/11.
- [Git for Windows](https://git-scm.com/downloads).
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) for container workflows.
- Node.js 20+ and npm for running Angular directly on Windows.
- SQL Server Express or another configured SQL Server instance for Workflow A.

### 1. Clone the repositories

~~~powershell
mkdir C:\dev
cd C:\dev

git clone https://github.com/aliahsan9/BusinessOS.git
git clone https://github.com/aliahsan9/BusinessOS_UI.git

cd .\BusinessOS
~~~

If C:\dev already exists, use it rather than creating it again.

### 2. Generate local configuration

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\deploy\scripts\setup-local.ps1
~~~

The setup script creates missing, gitignored local environment files and development certificates. It is designed not to overwrite existing local configuration. Keep credentials and signing keys out of source control.

### Workflow A — run the API and Angular on Windows

Use this workflow for IDE debugging and hot reload. It uses your configured local SQL Server instance and runs Qdrant through Docker.

Start the local infrastructure from the backend repository:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\deploy\scripts\start-dev.ps1 -Workflow A
~~~

In a separate terminal, start the API:

~~~powershell
dotnet run --project .\BusinessOS.API\BusinessOS.API.csproj --launch-profile http
~~~

In another terminal, start Angular:

~~~powershell
cd C:\dev\BusinessOS_UI
npm ci
npm start
~~~

Open the frontend at [http://localhost:4200](http://localhost:4200). The Angular development proxy forwards /api/v1 to the local API.

### Workflow B — containerized development

Use this workflow to run the API, Angular, Qdrant, and an isolated SQL Server development database in containers. Keep the backend and frontend repositories side by side as shown above.

From the backend repository:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\deploy\scripts\migrate-db.ps1 -Environment dev -Action update
powershell -NoProfile -ExecutionPolicy Bypass -File .\deploy\scripts\start-dev.ps1 -Workflow B
~~~

The first run may need to download the SQL Server container image. It requires Docker Desktop to be running and sufficient disk space and memory. The development database is separate from the existing Windows SQL Server database.

### Local service URLs

The exact ports depend on the selected workflow and its configuration.

| Service | Workflow A / B |
|---|---|
| Angular | [http://localhost:4200](http://localhost:4200) |
| API | [http://localhost:5162](http://localhost:5162) |
| Scalar | [http://localhost:5162/scalar](http://localhost:5162/scalar) |
| Qdrant dashboard | [http://localhost:6333/dashboard](http://localhost:6333/dashboard) |

For the HTTPS launch profile, the API also listens on https://localhost:7050. Use the matching URL for the profile you started.

### Stop local infrastructure

Use the stop script documented in [deploy/README.md](deploy/README.md). Stopping containers preserves named database and Qdrant volumes. Avoid docker compose down -v unless you intentionally want to delete the associated local data.

### More detailed setup instructions

The deployment guide includes Workflow A, Workflow B, staging, the production simulation, SQL Server connection modes, ports, certificates, and database safety notes:

- [Local Docker and Windows development guide](deploy/README.md)

---

## Configuration and secrets

Local configuration is environment-specific and should remain outside source control. The setup scripts create files under deploy/env/; review those files and [deploy/README.md](deploy/README.md) for the supported settings.

Common configuration areas include:

| Setting | Purpose |
|---|---|
| ConnectionStrings__DefaultConnection | SQL Server connection string |
| Jwt__Key | JWT signing key; use a strong private secret |
| Ai__OpenAiApiKey | Optional OpenAI API credential |
| Qdrant__Host | Qdrant host |
| Qdrant__Port | Qdrant client port |

Do not commit API keys, database passwords, JWT secrets, certificates, or populated environment files. Do not copy production credentials into local development.

---

## Database migrations

The application uses Entity Framework Core migrations with Microsoft SQL Server.

For the Marketing feature branch, the migration is named 20261215120000_AddMarketingModule. Review the migration and confirm the target connection string before applying it to any database.

From the backend repository root:

~~~powershell
dotnet ef database update --project .\BusinessOS.Infrastructure\BusinessOS.Infrastructure.csproj --startup-project .\BusinessOS.API\BusinessOS.API.csproj --context BusinessOSDbContext
~~~

This command targets the database selected by the active application configuration. Verify the connection string first. Never point a feature-branch migration at a production database without the project's normal review, backup, and release process.

---

## Build and test

Run the backend checks from the repository root:

~~~powershell
dotnet restore .\BusinessOS.slnx
dotnet build .\BusinessOS.slnx --no-restore
dotnet test .\BusinessOS.slnx --no-build
~~~

For frontend build and tests, switch to the [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI) repository and follow its package scripts:

~~~powershell
npm ci
npm run build
npm run test -- --watch=false
~~~

Some integration tests may require SQL Server, Qdrant, configured secrets, or other local services. A test that cannot run because a dependency is unavailable should be reported as not run, not as passed.

---

## Documentation

The backend documentation is maintained in the docs/ directory.

| Topic | Guide |
|---|---|
| Documentation index | [docs/README.md](docs/README.md) |
| Architecture and layering | [Architecture](docs/Architecture.md) |
| Project structure | [Folder structure](docs/Folder-Structure.md) |
| Request processing | [Request lifecycle](docs/Request-Lifecycle.md) |
| Authentication | [Authentication](docs/Authentication.md) |
| Authorization and RBAC | [Authorization](docs/Authorization.md) |
| Dependency injection | [Dependency injection](docs/Dependency-Injection.md) |
| Middleware | [Middleware](docs/Middleware.md) |
| CQRS and MediatR | [CQRS](docs/CQRS.md) |
| AI agent | [AI agent architecture](docs/AI-Agent.md) |
| Retrieval-Augmented Generation | [RAG](docs/RAG.md) |
| Prompt pipeline | [Prompt pipeline](docs/Prompt-Pipeline.md) |
| Qdrant and vector search | [Vector search](docs/Vector-Search.md) |
| Database and tenancy | [Database](docs/Database.md) |
| Entity relationships | [Entity relationships](docs/Entity-Relationships.md) |
| API routes | [API routes](docs/Controllers.md) |
| API versioning | [API versioning](docs/API-Versioning.md) |
| Logging and audit | [Logging](docs/Logging.md) |
| Error handling | [Error handling](docs/Error-Handling.md) |
| Deployment | [Deployment](docs/Deployment.md) |
| Business workflows | [Workflows](docs/Workflows.md) |
| Marketing module | [Marketing](docs/Marketing.md) |

---

## Contributing

Contributions, bug reports, documentation improvements, and focused feature proposals are welcome.

Before opening a pull request:

1. Check existing issues and pull requests to avoid duplicate work.
2. Create a focused feature or fix branch from the latest main.
3. Follow the existing architecture, naming, validation, and authorization conventions.
4. Add or update tests for behavior changes.
5. Run the relevant build and test commands.
6. Document configuration changes, migrations, and unsupported external integrations.
7. Include a clear summary and verification results in the pull request.

See [CONTRIBUTING.md](CONTRIBUTING.md) for repository contribution rules.

---

## Project direction

BusinessOS is actively evolving. Areas of continued development include improving AI-agent reliability, strengthening tenant isolation, expanding business workflows, improving retrieval quality, adding provider integrations where justified, and increasing automated test coverage.

For current implementation status, consult the code and the relevant feature documentation rather than assuming every roadmap item is already available.

---

## About

BusinessOS is developed by [Ali Ahsan](https://github.com/aliahsan9).

- GitHub: [@aliahsan9](https://github.com/aliahsan9)
- LinkedIn: [Ali Ahsan](https://www.linkedin.com/in/ali-ahsan-6895a9315/)

## License

See [LICENSE.txt](LICENSE.txt) for the repository's license.

---

## Related repository

The Angular web application is maintained separately:

[BusinessOS_UI — Angular frontend](https://github.com/aliahsan9/BusinessOS_UI)
