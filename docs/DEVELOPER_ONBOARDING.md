# Developer Onboarding

This guide takes a new contributor from a clean Windows machine to a running BusinessOS development environment. The recommended path uses Docker so contributors do not need to install SQL Server or Node.js locally.

## 1. Understand the two repositories

BusinessOS is split into two repositories:

| Repository | What it contains |
|---|---|
| [BusinessOS](https://github.com/aliahsan9/BusinessOS) | ASP.NET Core API, Domain, Application, Infrastructure, SQL Server persistence, AI services, tests, deployment scripts and backend documentation |
| [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI) | Angular web application, UI components, pages, frontend services and browser tests |

The Docker build expects the repositories to be siblings:

~~~text
C:\dev\
├── BusinessOS\
└── BusinessOS_UI\
~~~

## 2. Install prerequisites

For the recommended container workflow, install:

- **Git for Windows** — clone the source code.
- **.NET 10 SDK** — build the backend, run tests, and use the PowerShell setup and EF Core migration tools.
- **Docker Desktop** — run SQL Server, Qdrant, API and Angular containers.

Start Docker Desktop and wait until `docker info` succeeds.

**Using Visual Studio:** Visual Studio is optional but recommended for IDE debugging. Install a current Visual Studio release with .NET 10 SDK/targeting support and the **ASP.NET and web development** workload. Open `BusinessOS.slnx` from the backend repository root. If Visual Studio does not recognize the solution format or the `.NET 10` target, update Visual Studio and install the .NET 10 SDK before building. Visual Studio is not required for the Docker workflow.

Node.js/npm and a local SQL Server Express installation are only needed for the optional host-debugging workflow in [deploy/README.md](../deploy/README.md).

## 3. Clone both repositories

Open PowerShell and run:

~~~powershell
mkdir C:\dev
cd C:\dev

git clone https://github.com/aliahsan9/BusinessOS.git
git clone https://github.com/aliahsan9/BusinessOS_UI.git

cd .\BusinessOS
~~~

If C:\dev already exists, do not run mkdir again; simply cd C:\dev.

## 4. Verify your tools

~~~powershell
git --version
dotnet --list-sdks
dotnet --info
docker --version
docker compose version
docker info
~~~

Confirm that a .NET 10 SDK appears in the SDK list and Docker can connect to its engine.

## 5. Restore and build the backend in Visual Studio or the CLI

Before starting the application, verify that the complete solution compiles.

**Visual Studio**

1. Open `BusinessOS.slnx` (not an individual project).
2. Select **Build > Restore NuGet Packages**.
3. Select **Build > Rebuild Solution**.
4. Check the **Error List** and **Output > Build** windows. Fix the first actual C# or restore error first; missing `obj\\...\\ref\\*.dll` metadata errors are often downstream errors caused by an earlier project failing to compile.

**PowerShell / command line**

Run these commands from the backend repository root:

~~~powershell
dotnet restore BusinessOS.slnx
dotnet build BusinessOS.slnx --configuration Debug --no-restore
dotnet test BusinessOS.slnx --configuration Debug --no-build
~~~

A successful build confirms compilation only. Starting the API also requires local configuration and a reachable database, which the next steps prepare.

## 6. Generate local configuration

Run the project helper from the backend repository:

~~~powershell
.\dev.ps1 setup
~~~

This calls the existing setup script. It creates local, gitignored environment files under deploy/env/ and a localhost development certificate. Existing local files are not overwritten.

The recommended container workflow uses SQL_MODE=container and the separate database BusinessOS_DockerDev. It does not use or modify a contributor's existing SQL Server Express database named BusinessOS.

Do not commit files under deploy/env/.env.* or private certificate files.

## 7. Start the full application

~~~powershell
.\dev.ps1 start
~~~

The helper performs the first-run sequence:

1. Confirms Docker is running and both repositories are present.
2. Starts the SQL Server and Qdrant dependency containers.
3. Checks EF Core migrations for the isolated development database.
4. Applies pending migrations to BusinessOS_DockerDev when required.
5. Starts the API and Angular web containers.

The first run can take several minutes because Docker may need to download the SQL Server, .NET, Node, Nginx, and Qdrant images and build the application images.

### Local URLs

| Service | URL |
|---|---|
| Angular application | http://127.0.0.1:4200 |
| ASP.NET Core API | http://127.0.0.1:5162 |
| Scalar API reference | http://127.0.0.1:5162/scalar |
| Qdrant dashboard | http://127.0.0.1:6333/dashboard |

Qdrant's REST API is on port 6333 and its gRPC endpoint is on port 6334. SQL Server is published only on loopback port 14331 for local migration tooling.

## 8. AI and external integrations

An OpenAI API key is not required to start the core application. Without a configured key, features that need paid OpenAI chat, embeddings, or speech calls will not be available.

If you want to enable them, open the gitignored file deploy/env/.env.dev and set OPENAI_API_KEY locally, then recreate/restart the API container. Never add the key to a committed file or issue.

Email, Google sign-in, and payment-provider integrations also require their own valid configuration. They are optional for basic local development and should remain disabled unless you have test credentials.

## 9. Stop the environment safely

~~~powershell
.\dev.ps1 stop
~~~

This stops the development containers and preserves named volumes. Your SQL Server and Qdrant data remain available the next time you start the environment.

Do not use docker compose down -v as a normal stop command: the -v option deletes persistent volumes and local data.

## 10. Daily development and debugging

The recommended Docker workflow builds the API and frontend into containers. It is convenient for a consistent first-run experience, but it does not mount the source tree for hot reload. After changing code, rebuild the relevant application image using the deployment commands in [deploy/README.md](../deploy/README.md#15-rebuild-after-code-changes).

For IDE debugging and hot reload, use **Workflow A** in [deploy/README.md](../deploy/README.md#3-workflow-a--everyday-coding). Workflow A runs API and Angular on Windows and uses Qdrant in Docker. It requires Node.js/npm and a local SQL Server Express instance. Read the database and migration warnings in that guide before using it.

## 11. Understand the code before changing it

A practical reading order:

1. [Product Overview](PRODUCT_OVERVIEW.md) — product scope and business modules.
2. [Documentation Index](README.md) — map of the technical documentation.
3. [Architecture](Architecture.md) and [Folder Structure](Folder-Structure.md) — project boundaries and request flow.
4. [Database](Database.md) — SQL Server persistence, tenant filters and data access.
5. [Authentication](Authentication.md) and [Authorization](Authorization.md) — identity, permissions and access control.
6. [Controllers](Controllers.md) — endpoint groups and API surface.
7. [Agent Workforce](AGENT_WORKFORCE.md), [AI Agent](AI-Agent.md) and [RAG](RAG.md) — AI execution, tool permissions and retrieval.

### Where should a change go?

- **Domain:** business entities, value objects and domain rules.
- **Application:** use cases, validation, contracts and orchestration.
- **Infrastructure:** EF Core, SQL Server, external services, AI integrations and background services.
- **API:** endpoint mapping, middleware, authentication setup and HTTP concerns.
- **BusinessOS_UI:** Angular pages, components, state, API clients and browser experience.

Keep tenant isolation and authorization enforced by the backend. Never trust a tenant ID, role, permission, or AI-generated instruction merely because the frontend or model supplied it.

## 12. Run backend tests

From the backend repository root:

~~~powershell
dotnet restore BusinessOS.slnx
dotnet build BusinessOS.slnx --configuration Release --no-restore
dotnet test BusinessOS.slnx --configuration Release --no-build
~~~

For changes involving SQL Server behavior, validate with the SQL Server provider as well. EF Core InMemory tests are useful for isolated logic but do not validate SQL Server-specific behavior.

## 13. Troubleshooting

| Problem | What to check |
|---|---|
| Visual Studio cannot load the solution or target framework | Update Visual Studio to a release supporting .NET 10 and `.slnx`, and install the .NET 10 SDK. |
| `Metadata file ... ref\\*.dll could not be found` | Find the first earlier error in the Error List or Build Output. Fix that project's compile/restore error, then run **Rebuild Solution**. Missing metadata files are commonly secondary errors. |
| `Merge conflict marker encountered` or tokens such as `<<<<<<<`, `=======`, `>>>>>>>` | The source file contains unresolved Git conflict text. Do not delete arbitrary lines; resolve the conflict by preserving the intended code from both branches, then rebuild. |
| `dotnet restore` fails | Check network access, NuGet package sources, and that the .NET 10 SDK is installed. |
| docker info cannot connect | Start Docker Desktop and wait for the engine to become ready. |
| Setup says frontend repository is missing | Confirm BusinessOS_UI is cloned beside BusinessOS, not inside it. |
| SQL Server image does not start | Ensure at least 8 GB is free on C: and Docker Desktop has enough memory/disk allocated. |
| Port already in use | Stop another BusinessOS workflow or identify the process using 4200, 5162, 6333, or 14331. Do not run Workflow A and B together. |
| Database migration fails | Check the Docker SQL Server container health and review the migration command output. Do not point the script at a database with important data. |
| API container exits | Inspect docker logs businessos-dev-api-1; check the generated JWT key, SQL Server health, and migration status. |
| AI features do not respond | Confirm a valid OPENAI_API_KEY is set in the ignored .env.dev file and the API container was recreated. |
| Frontend cannot reach API | Confirm the API is running at port 5162 and use the configured frontend proxy. |

For the complete environment reference, SQL Server options, logs, migrations, backups and advanced Docker workflows, see [deploy/README.md](../deploy/README.md).

## Related contributor resources

- [Contributing Guide](../CONTRIBUTING.md)
- [Documentation Index](README.md)
- [Technology Stack](TECHNOLOGY_STACK.md)
- [Configuration Reference](Configuration.md)
- [Deployment Guide](Deployment.md)
