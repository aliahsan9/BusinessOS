# Database Architecture — Microsoft SQL Server

## Source of truth

**BusinessOS uses Microsoft SQL Server as its relational database. PostgreSQL and Npgsql are not the application's database provider.**

The active EF Core context is BusinessOS.Infrastructure.Data.BusinessOSDbContext. It extends ASP.NET Core Identity's IdentityDbContext<ApplicationUser, ApplicationRole, string> and implements IApplicationDbContext.

The runtime provider is configured with UseSqlServer(connectionString) in BusinessOS.Infrastructure/DependencyInjection.cs. The design-time factory in BusinessOS.Infrastructure/BusinessOSDbContextFactory.cs also uses UseSqlServer. The provider package is Microsoft.EntityFrameworkCore.SqlServer.

## Responsibilities

- Persist business, identity, tenant, agent, audit, billing, and vector-outbox records in SQL Server.
- Apply tenant and soft-delete query filters to configured entities.
- Populate tenant and audit metadata during SaveChanges.
- Enforce relational constraints, indexes, concurrency behavior, and EF Core migrations.
- Store vector synchronization outbox records transactionally with supported entity changes.

## Runtime data path

~~~mermaid
flowchart TD
    UseCase[API endpoint / application use case] --> Db[BusinessOSDbContext]
    Db --> Track[EF Core ChangeTracker]
    Track --> Rules[Assign tenant and audit fields]
    Rules --> Interceptors[VectorSyncOutboxInterceptor / SlowQueryInterceptor]
    Interceptors --> Tx[(SQL Server transaction)]
    Tx --> Rows[Business and identity rows]
    Tx --> Outbox[VectorSyncOutboxMessages]
    Outbox --> Worker[VectorSyncBackgroundService]
    Worker --> Qdrant[(Qdrant)]
~~~

## Connection string

The repository's development configuration currently targets a local SQL Server Express instance:

~~~text
Server=localhost\SQLEXPRESS;Database=BusinessOS;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=60
~~~

Use a connection string appropriate for your environment. Windows Integrated Security is suitable for a local Windows SQL Server instance; it is not suitable for a Linux container unless the required authentication setup is explicitly configured. For containers or hosted environments, use a dedicated SQL login or supported managed identity and store credentials in environment variables or a secret manager.

Environment variable override:

~~~powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=BusinessOS;User Id=businessos_app;Password=<secret>;Encrypt=True;TrustServerCertificate=False"
~~~

Never commit real credentials or production connection strings.

## Tenant isolation

The API resolves the authenticated user's tenant membership before database work. The optional X-Tenant-ID header is checked against the tenant associated with the authenticated user; a mismatched header is rejected. The resolved tenant is placed in the scoped tenant provider.

BusinessOSDbContext applies explicit EF Core global query filters to configured tenant-owned entities. Many filters combine TenantId == _tenantId with !IsDeleted. SaveChanges logic also:
- assigns the resolved tenant ID to newly added tenant-owned entities;
- prevents a normal update from changing an entity's tenant ID;
- applies audit metadata;
- runs quota-related save coordination.

**Important:** Global query filters are an application-level safeguard, not proof of SQL Server Row-Level Security. Every new tenant-owned entity/query must be reviewed for correct tenant filtering and tested for cross-tenant access. Privileged IgnoreQueryFilters calls must add explicit tenant constraints and require a legitimate privileged use case.

## Soft deletion and auditing

Where an entity implements the soft-delete contract, the application filters deleted rows from ordinary queries and tracks deletion metadata. Audit entities include tenant, entity, RBAC, and other operational records. Consult the actual entity configuration and SaveChanges implementation before assuming every table uses identical audit fields.

## Vector outbox consistency

The VectorSyncOutboxInterceptor detects configured entity changes and enqueues VectorSyncOutboxMessage records during the EF Core save pipeline. The outbox row is stored in the same SQL Server transaction as the corresponding relational change. VectorSyncBackgroundService later loads the tenant-scoped source record, projects searchable text, requests an embedding, and upserts/deletes the matching Qdrant point.

SQL Server remains the source of truth. Qdrant is a derived semantic index and must not be used as the authority for financial amounts, current inventory, permissions, or transactional state.

## Migrations

Migrations are maintained with the Infrastructure project and the SQL Server EF Core provider.

~~~powershell
dotnet ef migrations list --project BusinessOS.Infrastructure --startup-project BusinessOS.API
dotnet ef database update --project BusinessOS.Infrastructure --startup-project BusinessOS.API
~~~

Review generated SQL and migration diffs before applying to a shared or production database. Back up production before schema changes and use the deployment runbook.

## Testing

The solution includes SQL Server-specific tenant constraint tests and InMemory-based tests for selected logic. EF Core InMemory tests do not prove SQL Server behavior. Provider-sensitive features—transactions, constraints, indexes, SQL translation, migrations, and concurrency—must be covered by SQL Server integration tests.

## Key implementation files

- BusinessOS.Infrastructure/Data/BusinessOSDbContext.cs
- BusinessOS.Infrastructure/DependencyInjection.cs
- BusinessOS.Infrastructure/BusinessOSDbContextFactory.cs
- BusinessOS.Infrastructure/Migrations/
- BusinessOS.Infrastructure/VectorSearch/VectorSyncOutboxInterceptor.cs
- BusinessOS.Infrastructure/VectorSearch/VectorSyncBackgroundService.cs
- BusinessOS.API/Middleware/TenantMiddleware.cs

## Related documents

- [Configuration](Configuration.md)
- [Deployment](Deployment.md)
- [Entity Relationships](Entity-Relationships.md)
- [Backup and Recovery](../deploy/docs/BACKUP_AND_RECOVERY.md)
