# Contributing to BusinessOS

Thank you for considering a contribution. Contributions that improve reliability, security, usability, documentation, and developer experience are welcome.

## Before you begin

- Read the [Developer Onboarding guide](docs/DEVELOPER_ONBOARDING.md) and [documentation index](docs/README.md).
- Check existing [issues](https://github.com/aliahsan9/BusinessOS/issues) and pull requests before starting substantial work.
- For a large change, open an issue first so we can agree on scope and avoid duplicated effort.
- Keep changes focused. Do not combine unrelated refactoring with a feature or bug fix.

## Repository layout

BusinessOS is split across two repositories:

| Repository | Responsibility |
|---|---|
| [BusinessOS](https://github.com/aliahsan9/BusinessOS) | ASP.NET Core API, domain/application logic, infrastructure, persistence, tests, deployment and technical docs |
| [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI) | Angular web application, browser experience, UI components and frontend tests |

For the documented Docker development workflow, clone both repositories as sibling folders:

~~~text
your-workspace/
├── BusinessOS/
└── BusinessOS_UI/
~~~

The compose configuration builds the frontend from the sibling ../BusinessOS_UI directory.

## Local development

### Recommended: Windows + Docker workflow

This is the simplest supported full-stack path. It runs the API, Angular frontend, Qdrant, and an isolated SQL Server development database in containers.

1. Install Git for Windows, the .NET 10 SDK, and Docker Desktop.
2. Start Docker Desktop and wait until the engine is ready.
3. Clone both repositories into the same parent directory:

   ~~~powershell
   git clone https://github.com/aliahsan9/BusinessOS.git
   git clone https://github.com/aliahsan9/BusinessOS_UI.git
   cd BusinessOS
   ~~~

4. Generate ignored local environment files and a localhost certificate:

   ~~~powershell
   .\dev.ps1 setup
   ~~~

5. Start the application:

   ~~~powershell
   .\dev.ps1 start
   ~~~

   On first start, the helper starts SQL Server and Qdrant, applies EF Core migrations to the isolated BusinessOS_DockerDev database when needed, and then starts the API and web containers.

6. Open the frontend at http://127.0.0.1:4200. The API is at http://127.0.0.1:5162, and Scalar is at http://127.0.0.1:5162/scalar.
7. Stop the environment when finished:

   ~~~powershell
   .\dev.ps1 stop
   ~~~

The helper preserves Docker named volumes when stopping. Do not use docker compose down -v unless you intentionally want to delete local database and Qdrant data.

**Resource note:** The SQL Server container image is large. The startup script requires at least 8 GB free on the C: drive before pulling it. Docker Desktop also needs sufficient memory and disk allocation.

### Optional: run API and Angular on Windows

Use this workflow if you want IDE debugging and hot reload. It requires a local SQL Server Express instance and Node.js/npm in addition to Docker for Qdrant. It uses the host development configuration described in [deploy/README.md](deploy/README.md), so review the connection string and database target carefully before running migrations.

- Start Qdrant: .\deploy\scripts\start-dev.ps1 -Workflow A
- Run the API: dotnet run --project BusinessOS.API\BusinessOS.API.csproj --launch-profile http
- In the sibling frontend folder, run npm ci and then npm start.

This workflow uses the host SQL Server configuration. Do not point it at a database containing data you cannot afford to change.

## Making a change

1. Create a descriptive branch from the current default branch. Suggested prefixes: feature/, fix/, docs/, or chore/.
2. Find the relevant endpoint, use case, domain entity, service, or Angular feature before editing.
3. Keep business rules and authorization in the backend. Never rely on the browser or an LLM to enforce tenant isolation, permissions, or approval requirements.
4. Add or update tests for behavior changes.
5. Update documentation when setup, configuration, API behavior, architecture, or user-visible workflows change.
6. Run the relevant checks before opening a pull request.

## Backend checks

From the backend repository root:

~~~powershell
dotnet restore BusinessOS.slnx
dotnet build BusinessOS.slnx
dotnet test BusinessOS.slnx
~~~

For database-specific changes, also validate against Microsoft SQL Server. EF Core InMemory tests do not prove SQL Server query translation, constraints, indexes, or transaction behavior.

## Frontend checks

From the frontend repository root:

~~~powershell
npm ci
npm start
~~~

Run the test and production build scripts defined in the frontend repository's current package.json. Include their results in your pull request description.

## Pull request expectations

A good pull request should include:

- A clear problem statement and a concise explanation of the solution.
- The issue number, when one exists.
- Screenshots or a short recording for UI changes.
- Tests and commands run, including anything that could not be run.
- Configuration or migration notes, if applicable.
- Any known limitations or follow-up work.

Keep commits focused and use descriptive messages, for example:

- feat(inventory): add stock adjustment validation
- fix(auth): reject expired refresh tokens
- docs(onboarding): clarify local Docker setup

Do not commit secrets, local .env files, certificates/private keys, database backups, generated build output, or personal/customer data.

## Security and tenant-safety requirements

- Enforce authorization and tenant boundaries on the server.
- Validate tenant context from trusted server-side identity and membership data.
- Treat model output and tool arguments as untrusted input.
- Preserve confirmation requirements for mutating AI actions.
- Do not log credentials, tokens, sensitive customer data, or full secret-bearing configuration.
- Report suspected vulnerabilities privately to the repository maintainer rather than publishing exploit details in an issue.

## Questions

If a requirement or architecture decision is unclear, open a discussion issue with the context, expected behavior, and what you have already investigated. Thank you for helping make BusinessOS better.
