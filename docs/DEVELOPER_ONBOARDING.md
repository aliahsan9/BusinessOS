# Developer Onboarding

This guide helps a new contributor run and understand BusinessOS without guessing which database or repository to use.

## Repositories

- Backend/API: https://github.com/aliahsan9/BusinessOS
- Angular frontend: https://github.com/aliahsan9/BusinessOS_UI

The repositories are separate. The backend owns business rules, API contracts, authentication, authorization, tenant resolution, persistence, and AI tool execution. The Angular repository owns the browser experience and calls the backend API.

## Prerequisites

- Git.
- .NET 10 SDK.
- SQL Server (the checked-in local development connection string targets SQL Server Express at localhost\SQLEXPRESS).
- Docker Desktop for Qdrant.
- Node.js/npm compatible with the Angular frontend repository.
- Optional OpenAI API key for OpenAI-backed chat and embedding features.

## 1. Clone the backend

~~~powershell
git clone https://github.com/aliahsan9/BusinessOS.git
cd BusinessOS
~~~

## 2. Prepare SQL Server

BusinessOS uses **Microsoft SQL Server** for relational persistence.

The default local configuration in BusinessOS.API/appsettings.json targets:

~~~text
Server=localhost\SQLEXPRESS;Database=BusinessOS;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=60
~~~

Make sure the SQL Server Express instance is running and that the configured database can be created/accessed by your Windows account. If you use another SQL Server instance, override ConnectionStrings:DefaultConnection using User Secrets or an environment variable.

For example:

~~~powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=BusinessOS;User Id=businessos_app;Password=<secret>;Encrypt=True;TrustServerCertificate=False"
~~~

Do not use Windows Integrated Security from a Linux SQL Server container unless you have deliberately configured a compatible authentication mechanism.

## 3. Start Qdrant

The root docker-compose.yml starts Qdrant only; it does not start SQL Server or the API.

~~~powershell
docker compose -f docker-compose.yml up -d
docker compose -f docker-compose.yml ps
~~~

The local ports are REST 6333 and gRPC 6334. Qdrant is the semantic vector index; SQL Server remains the source of truth for business records.

## 4. Configure local secrets

~~~powershell
dotnet user-secrets init --project BusinessOS.API
dotnet user-secrets set "Jwt:Key" "<strong-local-secret-at-least-32-bytes>" --project BusinessOS.API
dotnet user-secrets set "Ai:OpenAiApiKey" "<openai-api-key>" --project BusinessOS.API
~~~

If required by your local setup, also set the SQL Server connection string and optional email/payment-provider credentials. Never commit secrets.

## 5. Restore, migrate, and run the API

~~~powershell
dotnet restore BusinessOS.slnx
dotnet build BusinessOS.slnx
dotnet ef database update --project BusinessOS.Infrastructure --startup-project BusinessOS.API
dotnet run --project BusinessOS.API
~~~

The deployment runbook documents the local API port and full container options. See [Deployment](Deployment.md) and [deploy/README.md](../deploy/README.md).

## 6. Run the Angular frontend

Clone the UI repository separately:

~~~powershell
git clone https://github.com/aliahsan9/BusinessOS_UI.git
cd BusinessOS_UI
npm ci
npm start
~~~

Check the frontend repository's README and environment/proxy configuration for the exact current start script and API target. The current local runbook documents the default API origin and Angular dev proxy.

## 7. Run tests

From the backend repository root:

~~~powershell
dotnet test BusinessOS.slnx
~~~

Some tests use EF Core InMemory for isolated application behavior. Provider-specific behavior must be validated against SQL Server integration tests; an InMemory test does not prove SQL Server transaction, constraint, index, or query translation behavior.

## Architecture for new contributors

1. Start with [Product Overview](PRODUCT_OVERVIEW.md) and [Architecture](Architecture.md).
2. Read [Database](Database.md) before changing entities, tenant filters, migrations, or persistence behavior.
3. Read [Agent Workforce](AGENT_WORKFORCE.md) before adding an AI tool or changing agent execution.
4. Find the relevant endpoint in [Controllers](Controllers.md) and its use case/service in Application or Infrastructure.
5. Keep authorization and tenant validation server-side. Never trust a tenant ID, role, permission, or action approval supplied only by the browser or model.
6. Add tests and update the relevant documentation in the same change.

## Common local problems

| Symptom | Checks |
|---|---|
| SQL connection refused | Verify SQL Server service/instance name, TCP settings, database availability, and connection string. |
| Login failed for SQL Server | Check Windows identity or SQL login permissions and verify the configured SQL Server instance. |
| Qdrant unavailable | Run docker compose ps and verify localhost:6333 and localhost:6334. |
| Missing JWT configuration | Set Jwt:Key using User Secrets or environment variables. |
| AI replies unavailable | Check Ai:OpenAiApiKey and configured provider/model options. |
| Vector search empty | Check Qdrant:Enabled, collection/vector size, embedding configuration, and outbox worker logs. |
| Frontend API errors | Check the Angular proxy/API base URL and confirm the backend is running. |

## Related documentation

- [Documentation Index](README.md)
- [Technology Stack](TECHNOLOGY_STACK.md)
- [Configuration](Configuration.md)
- [Database](Database.md)
- [Deployment](Deployment.md)
- [Backup and Recovery](../deploy/docs/BACKUP_AND_RECOVERY.md)
