# BusinessOS Repository Structure

## Repository boundaries

BusinessOS is split across two GitHub repositories:

- Backend/API: https://github.com/aliahsan9/BusinessOS
- Angular frontend: https://github.com/aliahsan9/BusinessOS_UI

This repository contains the .NET solution, backend source, tests, deployment assets, and technical documentation. The Angular application is not nested under this repository.

## Solution projects

The solution file is BusinessOS.slnx. Its project groups include:

| Project | Responsibility |
|---|---|
| BusinessOS.API | ASP.NET Core host, Minimal API endpoint groups, middleware, authentication/authorization, SignalR, OpenAPI, health checks. |
| BusinessOS.Application | Application contracts, DTOs, feature services, validation, and MediatR use cases where adopted. |
| BusinessOS.Domain | Domain entities, enums, and business concepts. |
| BusinessOS.Infrastructure | Active EF Core DbContext, SQL Server provider, migrations, Identity implementation, AI/agent runtime, Qdrant, external adapters, caching, and hosted services. |
| BusinessOS.Persistence | A project entry remains in the solution, but the current API references Infrastructure for persistence. The active DbContext and configuration are in Infrastructure; do not assume this project owns the runtime database implementation. |
| BusinessOS.UnitTests | Unit and focused infrastructure/security tests. |
| BusinessOS.IntegrationTests | API and integration-level behavior tests. |

## Simplified directory map

~~~text
BusinessOS/
├── .github/                         # GitHub workflows and repository automation
├── docs/                            # Product, architecture, API, AI, data, and operations docs
├── deploy/
│   ├── README.md                    # Windows/local Docker and deployment workflows
│   ├── docs/
│   │   └── BACKUP_AND_RECOVERY.md   # SQL Server backup and restore procedures
│   ├── scripts/                     # Deployment and database operation scripts
│   └── compose / environment files  # Full local/container deployment assets
├── BusinessOS.API/
│   ├── Endpoints/                   # Minimal API endpoint groups
│   ├── Middleware/                 # Tenant, exception, correlation, and request middleware
│   ├── Hubs/                        # SignalR hubs
│   ├── Authorization/               # Permission policy infrastructure
│   ├── Program.cs                   # API host and middleware composition
│   └── appsettings*.json            # Non-secret configuration defaults
├── BusinessOS.Application/
│   ├── Common/                      # Shared application contracts and abstractions
│   ├── Features/                    # Feature DTOs, interfaces, services, and use cases
│   └── DependencyInjection.cs       # Application registrations
├── BusinessOS.Domain/
│   ├── Common/                      # Base entity abstractions
│   ├── Entities/                    # Tenant and business entities
│   └── Enums/                       # Domain and workflow enums
├── BusinessOS.Infrastructure/
│   ├── AI/
│   │   ├── Agents/                  # Employee service, personas, planner, workflow runtime
│   │   ├── Copilot/                 # Copilot, context, memory, retrieval, and tools
│   │   └── ...                      # LLM clients and prompt services
│   ├── Data/
│   │   ├── Configurations/          # EF Core entity configurations
│   │   └── BusinessOSDbContext.cs   # Active Identity/EF Core DbContext
│   ├── Identity/                    # Identity and JWT implementations
│   ├── MultiTenancy/                # Tenant provider/context implementations
│   ├── Migrations/                  # EF Core migrations for SQL Server
│   ├── VectorSearch/                # Qdrant, embeddings, outbox, and background sync
│   ├── DependencyInjection.cs       # SQL Server and infrastructure registrations
│   └── BusinessOSDbContextFactory.cs# Design-time SQL Server DbContext factory
├── BusinessOS.IntegrationTests/     # Integration test project
├── BusinessOS.UnitTests/            # Unit test project
├── BusinessOS.slnx                  # .NET solution
├── Directory.Build.props            # Shared MSBuild properties
├── Directory.Packages.props         # Central package version management
├── docker-compose.yml               # Local Qdrant service only
└── README.md                        # Project overview and quick start
~~~

The map is intentionally representative, not an exhaustive file listing. Use the current repository tree when adding new files.

## Persistence ownership

The active relational persistence path is:

1. API calls Infrastructure registrations through AddInfrastructure.
2. Infrastructure registers BusinessOSDbContext and configures UseSqlServer.
3. BusinessOSDbContext implements IApplicationDbContext and exposes tenant-scoped business DbSets.
4. EF Core migrations are maintained under BusinessOS.Infrastructure/Migrations.
5. The design-time factory uses the same SQL Server provider.

The root docker-compose.yml starts Qdrant only. SQL Server is an external local dependency by default (the checked-in development connection string targets SQL Server Express); the deploy runbook also documents an optional SQL Server container workflow.

## Where to make common changes

| Change | Start here |
|---|---|
| Add an HTTP endpoint | BusinessOS.API/Endpoints |
| Add a domain entity or enum | BusinessOS.Domain/Entities or Enums |
| Add an application DTO or service contract | BusinessOS.Application/Features |
| Implement a business/AI service | BusinessOS.Infrastructure |
| Add a database entity mapping | BusinessOS.Infrastructure/Data/Configurations |
| Add or update a migration | BusinessOS.Infrastructure/Migrations |
| Change tenant resolution | BusinessOS.API/Middleware and BusinessOS.Infrastructure/MultiTenancy |
| Add an AI employee tool | BusinessOS.Infrastructure/AI/Agents/Tools and Runtime |
| Change vector indexing | BusinessOS.Infrastructure/VectorSearch |
| Add tests | BusinessOS.UnitTests or BusinessOS.IntegrationTests |
| Change the browser UI | BusinessOS_UI repository |

## Architecture rules

- Keep domain concepts independent of API and infrastructure implementation details.
- Keep SQL Server access behind the active DbContext/application abstractions.
- Tenant ownership and authorization must be enforced by backend code.
- Use Microsoft SQL Server and the EF Core SQL Server provider for relational persistence and migration examples.
- Keep generated build output, secrets, and local environment files out of source control.
- Update the relevant docs index when adding a new maintained document.
