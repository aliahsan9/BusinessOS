# Marketing module

The Marketing API is a tenant-scoped persistence module mapped under API v1 at `/api/v1/marketing`. It uses the existing `BusinessOSDbContext`, SQL Server provider, tenant provider, JWT authentication, API version set, and Nalva authorization permissions. No separate database or ORM is introduced.

## Persistence

- `MarketingBrandProfile`: one active profile per tenant.
- `MarketingCampaign`: tenant-owned campaign planning and status.
- `MarketingContent`: content draft and approval lifecycle.
- `MarketingPublishJob`: idempotent persisted schedule records.
- `MarketingResearchReport`: user-recorded findings and source references.
- `MarketingPolicy`: tenant-owned policy metadata and rules JSON.

All entities inherit the existing `AuditableEntity`, carry `TenantId`, are configured in `MarketingConfigurations`, and are covered by DbContext tenant and soft-delete query filters. The DbContext also assigns tenant IDs on insert using the authenticated tenant context. API request bodies do not accept tenant IDs.

## API routes

| Method | Route | Behavior |
| --- | --- | --- |
| GET | `/overview` | Counts persisted campaigns, content states, jobs, research and brand presence. |
| GET/POST/PUT | `/brand` | Read, create and update the tenant's brand profile. |
| GET/POST | `/campaigns` | List and create campaigns. |
| GET/PUT/DELETE | `/campaigns/{id}` | Read, update and soft-delete a campaign. |
| POST | `/campaigns/{id}/pause`, `/resume` | Change campaign status. |
| GET/POST/PUT | `/content` | List, create and update draft content. |
| GET | `/content/{id}` | Read a content item. |
| POST | `/content/{id}/submit` | Submit a draft for review. |
| POST | `/content/{id}/approve`, `/reject` | Approve or reject reviewed content. |
| POST | `/content/{id}/schedule` | Persist a future schedule for approved content. |
| POST | `/content/{id}/archive`, `/cancel-schedule` | Archive content or cancel a pending schedule. |
| GET | `/calendar?from=...&to=...` | Return persisted scheduled content in a UTC date range. |
| POST | `/calendar/reschedule` | Reschedule a pending publishing job. |
| GET/POST | `/research` | List and record research notes/findings. |
| GET | `/analytics` | Return calculated counts from tenant-owned rows. |
| GET/POST/PUT | `/policy` | Read and maintain simple tenant policy metadata. |
| GET | `/accounts` | Explicitly reports account discovery availability. |
| GET | `/reports/performance` | Returns 501 until a provider metrics adapter exists. |
| GET | `/assets` | Returns 501 until a Marketing asset metadata adapter is available. |
| POST | `/analytics/sync`, `/assets/graphic` | Return 501 because provider sync and graphic generation are not implemented. |

## Authorization

Read operations use `Nalva.View`; writes use `Nalva.Manage`; content approval/rejection uses `Nalva.Approve`. These reuse the existing permission catalog and authorization handler. Owners/admins and existing roles with Nalva permissions retain the permission behavior already seeded by the application.

## External capabilities and limitations

- Scheduling creates a SQL Server job record; no worker or social-platform adapter publishes it. A job in `Pending` means queued locally, not published.
- The content `Published` count only includes records explicitly persisted with that status. This module does not mark scheduled items published.
- Reach, impressions, engagement, clicks, conversions and ROI are unavailable until a verified provider analytics adapter exists.
- Accounts are reported unavailable by this module. The Angular screen can still use the existing Integrations marketplace fallback.
- The existing file store is not yet linked to marketing content/campaign asset metadata, so the Marketing assets endpoint returns 501 rather than exposing unrelated stored files as marketing assets.
- Research records store submitted findings and source references. The API does not fabricate or independently verify research.

## Migration and local run

The feature branch includes `20261215120000_AddMarketingModule`. Apply it from the repository root:

```powershell
dotnet ef database update --project .\BusinessOS.Infrastructure\BusinessOS.Infrastructure.csproj --startup-project .\BusinessOS.API\BusinessOS.API.csproj --context BusinessOSDbContext
```

Run the API using the existing local configuration and SQL Server connection string. In Development, open the existing Scalar reference and select the v1 document. Marketing endpoints are grouped under the `Marketing` tag.

## Verification status

The GitHub file-editing session can commit repository changes but cannot execute the repository's local .NET SDK, SQL Server, Node.js or Angular CLI. Run restore/build/tests and apply the migration locally before merging. No build or test pass is claimed by this change.
