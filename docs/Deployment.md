# Deployment Guide

This page describes the supported deployment shape and points to the detailed, environment-specific runbook. BusinessOS uses **Microsoft SQL Server** for relational persistence and Qdrant for vector search.

## Components

| Component | Role | Deployment note |
|---|---|---|
| BusinessOS API | ASP.NET Core 10 Minimal API | Runs as the backend service. |
| Angular UI | Angular 19 SPA | Maintained in [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI), deployed separately from this backend repository. |
| Microsoft SQL Server | System-of-record relational database | Existing local Windows development configuration targets localhost\SQLEXPRESS; container/hosted environments need their own SQL Server connection string. |
| Qdrant | Vector storage and semantic search | Local root compose publishes REST 6333 and gRPC 6334. |
| OpenAI / configured LLM client | Chat and embeddings | Optional credentials are supplied through environment configuration. |

## Important: root Docker Compose file

The root docker-compose.yml starts **Qdrant only**. It does not start SQL Server or the API. This is intentional for the local workflow where the API and Angular run on Windows and connect to an existing SQL Server instance.

Start Qdrant:

~~~powershell
docker compose -f docker-compose.yml up -d
docker compose -f docker-compose.yml ps
~~~

Ensure your SQL Server instance is running and that ConnectionStrings:DefaultConnection points to it.

## Run the API locally

~~~powershell
dotnet restore BusinessOS.slnx
dotnet build BusinessOS.slnx
dotnet ef database update --project BusinessOS.Infrastructure --startup-project BusinessOS.API
dotnet run --project BusinessOS.API
~~~

Use User Secrets or environment variables for Jwt:Key, AI credentials, and any provider secrets. Never commit secrets.

## Full local/container deployment

For the complete Windows workflow, optional SQL Server container, compose profiles, staging-like setup, ports, environment files, and operational scripts, follow the maintained runbook:

**[deploy/README.md — Local Docker and Windows Runbook](../deploy/README.md)**

That runbook is the source of truth for the repository's current containerized workflows. Do not copy an old PostgreSQL compose example; the relational database is SQL Server.

## Production checklist

- Provision a supported Microsoft SQL Server instance and a dedicated least-privilege application login or managed identity.
- Use TLS and certificate validation for SQL Server connections.
- Store connection strings, JWT keys, OpenAI credentials, SMTP credentials, and payment-provider secrets in a secret manager.
- Configure Qdrant persistence, authentication, backups, network restrictions, and capacity.
- Apply reviewed EF Core migrations as a controlled deployment step.
- Deploy the API and Angular UI separately and configure the correct frontend origin/CORS/return URLs.
- Configure trusted reverse proxies in ForwardedHeaders:KnownProxies.
- Configure HTTPS, rate limits, health checks, structured logs, and alerting.
- Back up SQL Server and test restore procedures before relying on stated RPO/RTO targets.
- Verify tenant isolation and permission checks using production-like integration tests.

## Health and troubleshooting

The API registers health checks for the relational database and Qdrant. Consult the current API route map for the exact health URLs. Check API logs, SQL Server connectivity, Qdrant reachability, and environment configuration independently.

## Related documents

- [Database](Database.md)
- [Configuration](Configuration.md)
- [API Versioning](API-Versioning.md)
- [Backup and Recovery](../deploy/docs/BACKUP_AND_RECOVERY.md)
