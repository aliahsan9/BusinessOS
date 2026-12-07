# Dependency Injection and Service Registration

## Overview

BusinessOS uses the built-in ASP.NET Core dependency injection container. Registration is organized around the Application and Infrastructure extension methods, followed by API-host registrations in Program.cs.

## Registration path

The API host currently registers:

1. builder.Services.AddApplication() from BusinessOS.Application.
2. builder.Services.AddInfrastructure(builder.Configuration) from BusinessOS.Infrastructure.
3. Additional API-specific services in BusinessOS.API/Program.cs, including middleware-related dependencies, rate limiting, SignalR, authentication/authorization, health checks, and API versioning.

The active BusinessOSDbContext, SQL Server provider, Identity stores, Qdrant client, AI services, and background workers are registered by AddInfrastructure. Do not document AddPersistence as the active runtime registration path: the API project references Application and Infrastructure, and the DbContext registration currently lives in Infrastructure.

## Registration overview

~~~mermaid
flowchart TD
    Program[BusinessOS.API Program.cs] --> App[AddApplication]
    Program --> Infra[AddInfrastructure]
    Program --> Api[API host registrations]
    App --> Med[ MediatR handlers and pipeline behaviors ]
    App --> Validation[FluentValidation validators]
    Infra --> Db[BusinessOSDbContext with UseSqlServer]
    Infra --> Identity[ASP.NET Core Identity and JWT services]
    Infra --> Ai[AI and agent runtime]
    Infra --> Qdrant[Qdrant client and vector services]
    Infra --> Hosted[Vector sync and backfill hosted services]
    Infra --> Integrations[Email, payment, and external service adapters]
    Api --> Http[Middleware, auth, rate limits, SignalR, API versioning]
~~~

## Database registration

Infrastructure configures BusinessOSDbContext with Entity Framework Core's SQL Server provider using ConnectionStrings:DefaultConnection. When UseInMemoryDatabase is enabled, the application can use EF Core InMemory for selected test scenarios. InMemory is not a substitute for SQL Server integration tests.

The context is registered through AddDbContext and AddDbContextFactory with scoped factory lifetime. SQL Server interceptors include vector outbox synchronization and slow-query diagnostics.

## Service lifetime guidance

Exact lifetimes are defined in BusinessOS.Infrastructure/DependencyInjection.cs and should be checked before changing a registration.

| Lifetime | Intended use | Examples in the current registration |
|---|---|---|
| Singleton | Stateless/shared clients or thread-safe infrastructure shared across requests | Cache service, Qdrant client/vector store, entity projector registry, interceptors |
| Scoped | Request/tenant/user-specific services and DbContext access | BusinessOSDbContext, tenant provider/context, current-user services, application business services |
| Transient | Lightweight services created when requested | Validators or handlers where registered with transient semantics |

Do not infer the lifetime of every interface from this table. Confirm the registration at the implementation before changing it.

## Configuration and options

Typed options are bound from configuration sections such as Ai, Jwt, Qdrant, VectorSync, cache, and logging performance settings. Environment variables override JSON configuration in deployed environments.

See [Configuration](Configuration.md) for the current configuration matrix and secret-handling rules.

## Common pitfalls

- **Captive dependency:** Do not inject scoped services such as BusinessOSDbContext or tenant context into singleton services.
- **Tenant leakage:** Never store request-specific tenant or user state in singleton fields.
- **Provider mismatch:** Keep runtime and design-time EF Core configuration on SQL Server.
- **Duplicate registrations:** Check existing extension methods before adding another registration for the same interface.
- **Background service scope:** Hosted services should create an IServiceScope before resolving scoped DbContext or application services.
- **InMemory assumptions:** Test SQL Server-specific transactions, constraints, migrations, and query translation against SQL Server.

## Key source files

- BusinessOS.API/Program.cs
- BusinessOS.Application/DependencyInjection.cs
- BusinessOS.Infrastructure/DependencyInjection.cs
- BusinessOS.Infrastructure/BusinessOSDbContextFactory.cs
- BusinessOS.Infrastructure/Data/BusinessOSDbContext.cs

## Related documents

- [Architecture](Architecture.md)
- [Services](Services.md)
- [Database](Database.md)
- [Configuration](Configuration.md)
