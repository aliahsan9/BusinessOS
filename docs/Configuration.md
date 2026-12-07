# Configuration and Environment Variables

BusinessOS uses ASP.NET Core configuration providers. JSON configuration supplies non-secret defaults; environment variables and User Secrets override those values. Production credentials belong in a secret manager or deployment environment, never in Git.

## Relational database

The only configured relational provider is **Microsoft SQL Server** through Entity Framework Core's Microsoft.EntityFrameworkCore.SqlServer provider.

| Setting | Purpose |
|---|---|
| ConnectionStrings:DefaultConnection | SQL Server connection string |
| ConnectionStrings__DefaultConnection | Environment-variable form |

The checked-in development default points to localhost\SQLEXPRESS using Windows Integrated Security. Change it for Docker, CI, staging, or production.

Example (PowerShell):

~~~powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=BusinessOS;User Id=businessos_app;Password=<secret>;Encrypt=True;TrustServerCertificate=False"
~~~

Do not put passwords in committed appsettings*.json files.

## Core settings

| Section / key | Purpose | Notes |
|---|---|---|
| Jwt:Key | JWT signing secret | Supply via User Secrets or Jwt__Key; use a strong secret of at least 32 bytes. |
| Jwt:Issuer | Token issuer | Must match token validation configuration. |
| Jwt:Audience | Token audience | Must match the API contract. |
| Jwt:ExpiryMinutes | Access-token lifetime | Current development configuration uses a short-lived access token. |
| Auth:RefreshTokenDays | Refresh-token lifetime | Keep consistent with session policy. |
| Ai:ApiKey, Ai:BaseUrl, Ai:ModelId | Configured Cursor-compatible LLM client | Used by the alternate configured chat client. |
| Ai:OpenAiApiKey | OpenAI credential | Required for OpenAI-backed capabilities. |
| Ai:OpenAiModel | Chat model selection | Use a model supported by the configured client. |
| Ai:OpenAiEmbeddingModel | Embedding model | Must match the configured vector dimensions. |
| Qdrant:Enabled | Enable vector operations | When disabled, vector background processing is skipped. |
| Qdrant:Host | Qdrant host | Common local host value: localhost. |
| Qdrant:Port | Qdrant gRPC port | The repository's local compose publishes gRPC on 6334. |
| Qdrant:CollectionName | Vector collection | Keep aligned with the deployed collection. |
| Qdrant:VectorSize | Embedding dimension | Must match the embedding model output. |
| App:FrontendBaseUrl | Frontend origin | Used by flows that construct browser return links. |
| Email:Enabled | Enable email delivery | Leave disabled until SMTP is configured and tested. |
| Email:SmtpHost, Email:SmtpPort, Email:Username, Email:Password | SMTP configuration | Password is secret. |
| ForwardedHeaders:KnownProxies | Trusted reverse proxies | Configure explicit trusted proxy IPs; do not trust arbitrary forwarded headers. |

Payment-provider settings are optional and vary by enabled provider. See [Billing](Billing.md) and the provider-specific options in the application configuration. Development must use provider sandbox/test credentials.

## Local setup with User Secrets

Run from the repository root:

~~~powershell
dotnet user-secrets init --project BusinessOS.API
dotnet user-secrets set "Jwt:Key" "<strong-local-secret>" --project BusinessOS.API
dotnet user-secrets set "Ai:OpenAiApiKey" "<openai-key>" --project BusinessOS.API
~~~

For a local SQL Server Express installation, the repository's development connection string can be used if the instance and database exist. For another SQL Server instance, override ConnectionStrings:DefaultConnection.

## Configuration precedence

ASP.NET Core's normal provider order applies: later providers override earlier ones. In typical hosting, environment variables override JSON configuration. User Secrets are for local development and should not be treated as production secret storage.

## Operational rules

- Never log API keys, passwords, bearer tokens, refresh tokens, or full connection strings.
- Use a dedicated least-privilege SQL Server login for deployed environments.
- Require TLS for production SQL Server connections and validate certificates.
- Configure Qdrant network access and API keys for non-local deployments.
- Use separate credentials and databases for development, test, staging, and production.
- Validate configuration at startup where the application defines required options.
- Document any newly introduced setting in this file and the relevant deployment guide.

## Related documents

- [Database](Database.md)
- [Deployment](Deployment.md)
- [Billing](Billing.md)
- [Backup and Recovery](../deploy/docs/BACKUP_AND_RECOVERY.md)
