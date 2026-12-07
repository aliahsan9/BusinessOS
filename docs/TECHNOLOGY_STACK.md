# BusinessOS Technology Stack

This page records the technology choices verified in the current repository. It is not a list of proposed future technologies.

| Layer | Technology | Role |
|---|---|---|
| Backend runtime | .NET 10 / ASP.NET Core | API host and application runtime |
| HTTP API | ASP.NET Core Minimal APIs | Versioned endpoint groups and route contracts |
| Architecture | Domain / Application / Infrastructure / API | Separation of business concepts, use cases, adapters, and HTTP hosting |
| Application mediation | MediatR | In-process command/query dispatch where the feature uses it |
| Validation | FluentValidation | Request/use-case validation |
| Relational database | **Microsoft SQL Server** | Authoritative business and identity persistence |
| ORM | Entity Framework Core 10 | Mapping, query filters, migrations, and SQL Server access |
| SQL Server provider | Microsoft.EntityFrameworkCore.SqlServer | EF Core provider; no Npgsql/PostgreSQL provider is configured |
| Identity | ASP.NET Core Identity | User and role persistence |
| API authentication | JWT Bearer | Authenticated API sessions |
| Authorization | RBAC and dynamic permission policies | Server-side access control |
| AI chat | OpenAI-backed client and configured LLM routing | Natural-language responses and tool loop |
| Embeddings | OpenAI embedding client | Vector representation of indexed content |
| Vector database | Qdrant | Semantic search index; not the system of record |
| Background processing | ASP.NET Core hosted services | Vector sync and backfill workers |
| Realtime | SignalR | Notifications and live UI updates |
| Logging | Serilog | Structured console/file logs and context enrichment |
| PDF generation | QuestPDF | Report/document generation |
| Payments | Provider adapters and Stripe package | Optional payment and subscription integrations; verify enabled providers in configuration |
| Frontend | Angular 19 | Separate repository: BusinessOS_UI |
| Styling/UI | Bootstrap and SCSS | Frontend presentation layer |
| Local infrastructure | Docker Compose | Qdrant and documented optional SQL Server container workflow |
| Tests | xUnit-based unit and integration projects | Automated behavior and API/security verification |

## Database choice: SQL Server

The application registers BusinessOSDbContext with UseSqlServer. Its design-time factory uses the same provider. The development connection string currently targets a local SQL Server Express instance. See [Database](Database.md) and [Configuration](Configuration.md).

## AI and vector boundary

SQL Server stores authoritative business records, identity, agent profiles/workflow state, audit records, and vector outbox entries. Qdrant stores derived vector points for semantic retrieval. OpenAI-backed embedding generation populates those points. A vector result must not be treated as the authority for current balances, stock counts, permissions, or transaction state.

## Repository links

- [Backend/API](https://github.com/aliahsan9/BusinessOS)
- [Angular frontend](https://github.com/aliahsan9/BusinessOS_UI)
