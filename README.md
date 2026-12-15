# BusinessOS — A Multi-Tenant ERP Platform with an AI-Powered Workforce for Modern Businesses
**One platform to manage your business. One intelligent assistant to help you run it.**

BusinessOS is an AI-powered, multi-tenant business management platform designed to help freelancers, startups, agencies, and growing businesses manage their operations from a unified workspace.

From customer relationships and inventory to sales, procurement, invoicing, and financial analytics, BusinessOS brings essential business operations together. Its AI-powered assistant combines tool execution and Retrieval-Augmented Generation (RAG) to help users interact with business information more naturally.

Built with **ASP.NET Core, .NET 10, Angular 19, Microsoft SQL Server, Qdrant, and OpenAI**, BusinessOS explores how modern enterprise architecture and AI agent capabilities can work together in a practical business application. The solution is maintained in two repositories: this repository contains the backend/API and supporting services, while the separate Angular repository contains the web frontend.

---

<!--
PROJECT VISUALS:
Add real screenshots to docs/assets/ before publishing.
Recommended: dashboard, inventory, sales, and AI assistant.
-->
<img width="1920" height="1080" alt="business_os" src="https://github.com/user-attachments/assets/69688b96-800c-484c-80c1-55c673dadea3" />
<!-- <p align="center">
  <img src="docs/assets/businessos-dashboard.png" alt="BusinessOS Dashboard" width="100%">
</p> -->

<p align="center">
  <strong>Manage operations. Understand your data. Work smarter with AI.</strong>
</p>

<p align="center">
  <a href="#-key-features">Features</a> •
  <a href="#-architecture">Architecture</a> •
  <a href="#-technology-stack">Tech Stack</a> •
  <a href="#-getting-started">Getting Started</a> •
  <a href="#-documentation">Documentation</a> •
  <a href="CONTRIBUTING.md">Contributing</a>
</p>

---

## The Problem We're Solving

Growing businesses often manage inventory, customers, sales, finances, and daily operations across disconnected tools and spreadsheets.

This creates fragmented information, manual work, limited visibility, and difficulty making informed decisions.

**BusinessOS brings these operations into one platform, with an AI assistant that makes business information easier to access and interact with.**

## Key Features

### Business Management

- **Inventory Management** — Organize products, monitor stock, and manage inventory operations.
- **Customer Relationship Management** — Maintain customer information and business relationships.
- **Sales & Order Management** — Manage sales transactions and order workflows.
- **Procurement** — Support purchasing and supplier-related operations.
- **Invoicing & Finance** — Manage invoicing and access financial information.
- **Business Analytics** — Understand business activity through analytics and reporting.

### AI-Powered Business Assistant

BusinessOS integrates an AI assistant designed to interact with business information and support natural-language workflows.

- **AI Tool Execution** — Connect natural-language requests with application capabilities.
- **Retrieval-Augmented Generation (RAG)** — Retrieve relevant business knowledge using vector search.
- **Semantic Search** — Find relevant information based on meaning rather than exact keyword matches.
- **Context-Aware Responses** — Ground responses in available business context.
- **Voice Interaction** — Support voice-based interaction through speech synthesis.

### Enterprise-Oriented Engineering

- Multi-tenant application architecture.
- Authentication with ASP.NET Core Identity and JWT.
- Role-Based Access Control (RBAC) and permission policies.
- Clean Architecture and separation of concerns.
- CQRS-based application workflows.
- Structured logging and centralized error handling.
- Containerized infrastructure with Docker.

---

## AI Architecture

The interesting part of BusinessOS is not simply connecting an LLM to a chat interface.

The goal is to connect AI capabilities with actual application functionality while maintaining application-level authorization and business context.

The AI integration combines:

| Component | Responsibility |
|---|---|
| OpenAI | Language generation and embeddings |
| AI Agent | Interprets requests and coordinates tools |
| RAG Pipeline | Retrieves relevant contextual information |
| Qdrant | Stores and searches vector embeddings |
| Business APIs | Provide application functionality |
| Tenant Context | Supports tenant-scoped business operations |

**Design principle:** AI-generated responses should not replace business logic or server-side authorization. Application permissions and business rules remain the responsibility of the backend.

---

## Architecture

BusinessOS follows Clean Architecture and Domain-Driven Design principles to separate business logic, application workflows, infrastructure, and API delivery.

### High-Level System Architecture

The active EF Core DbContext and SQL Server provider registration live in BusinessOS.Infrastructure. The solution contains a BusinessOS.Persistence project, but the API currently references Infrastructure for its runtime persistence path.

```mermaid
graph TD
    Client[Web & Mobile Clients]

    Client --> API[BusinessOS API]

    subgraph Backend["BusinessOS Backend"]
        API --> Middleware[Middleware Pipeline]
        Middleware --> Endpoints[Minimal API Endpoints]
        Endpoints --> CQRS[MediatR CQRS Pipeline]

        CQRS --> App[Application Layer]
        App --> Domain[Domain Layer]

        App --> Infra[Infrastructure Layer]
        Infra --> Agent[AI Agent & Planner]
        Infra --> RAG[RAG & Retrieval Pipeline]
        Infra --> Sync[Vector Synchronization]

        Infra --> DB[(Microsoft SQL Server)]
        Sync --> VectorDB[(Qdrant)]
    end

    Agent --> OpenAI[OpenAI API]
    RAG --> VectorDB
    Agent --> App
```

### Architectural Principles

- Separation of concerns through independent application layers.
- Dependency inversion and dependency injection.
- Domain-focused business logic.
- CQRS for separating application commands and queries.
- Middleware-based request processing.
- Centralized exception handling and structured logging.
- Integration boundaries for external AI and infrastructure services.

---

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | ASP.NET Core, .NET 10 Web API |
| Frontend | Angular |
| Architecture | Clean Architecture, DDD, CQRS |
| Application Mediation | MediatR |
| Database | Microsoft SQL Server, Entity Framework Core 10 |
| Vector Database | Qdrant |
| AI & LLM | OpenAI API |
| Embeddings | text-embedding-3-small |
| AI Agent | LLM-based and heuristic tool routing |
| Authentication | ASP.NET Core Identity, JWT |
| Authorization | RBAC, Dynamic Permission Policies |
| Real-Time Communication | SignalR |
| Document Generation | QuestPDF |
| Logging | Serilog |
| Infrastructure | Docker, Docker Compose |

---

## Documentation

BusinessOS includes detailed technical documentation to help developers understand the architecture, implementation, and internal workflows.

| Area | Documentation |
|---|---|
| Documentation Overview | [Documentation Index](docs/README.md) |
| Product Overview | [Product Overview](docs/PRODUCT_OVERVIEW.md) |
| Verified Technology Stack | [Technology Stack](docs/TECHNOLOGY_STACK.md) |
| AI Employee Runtime | [Agent Workforce](docs/AGENT_WORKFORCE.md) |
| Developer Setup | [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md) |
| Implementation Status | [Roadmap and Status](docs/ROADMAP_AND_STATUS.md) |
| Architecture | [Architecture & Layering](docs/Architecture.md) |
| Project Structure | [Folder Structure](docs/Folder-Structure.md) |
| Request Processing | [Request Lifecycle](docs/Request-Lifecycle.md) |
| Authentication | [Authentication](docs/Authentication.md) |
| Authorization | [Authorization & RBAC](docs/Authorization.md) |
| Dependency Injection | [Dependency Injection](docs/Dependency-Injection.md) |
| Middleware | [Middleware Pipeline](docs/Middleware.md) |
| CQRS | [CQRS & MediatR](docs/CQRS.md) |
| AI Agent | [AI Agent Architecture](docs/AI-Agent.md) |
| RAG | [Retrieval-Augmented Generation](docs/RAG.md) |
| Prompt Engineering | [Prompt Pipeline](docs/Prompt-Pipeline.md) |
| Vector Search | [Qdrant & Vector Search](docs/Vector-Search.md) |
| Database | [Database & Multi-Tenancy](docs/Database.md) |
| Entity Relationships | [ERD & Database Schema](docs/Entity-Relationships.md) |
| Services | [Application Services](docs/Services.md) |
| API Routes | [API Route Reference](docs/Controllers.md) |
| API Workflows | [API Flow Diagrams](docs/API-Flow.md) |
| Configuration | [Configuration Reference](docs/Configuration.md) |
| Logging | [Logging & Audit Trails](docs/Logging.md) |
| Error Handling | [Error Handling](docs/Error-Handling.md) |
| Deployment | [Docker & Deployment](docs/Deployment.md) |
| Business Workflows | [Domain Workflows](docs/Workflows.md) |

---

## Getting Started

The easiest way for a new contributor to run the complete application is the **Windows + Docker workflow**. It starts the API, Angular frontend, Qdrant, and an isolated Microsoft SQL Server development database. You do not need to install SQL Server or Node.js locally for this workflow.

### Prerequisites

- [Git for Windows](https://git-scm.com/downloads)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) running with its engine ready

### 1. Clone both repositories side by side

The backend Docker Compose configuration uses the sibling frontend folder as its build context. Keep both repositories under the same parent directory:

~~~powershell
mkdir C:\dev
cd C:\dev

git clone https://github.com/aliahsan9/BusinessOS.git
git clone https://github.com/aliahsan9/BusinessOS_UI.git

cd .\BusinessOS
~~~

If C:\dev already exists, simply change into it instead of creating it again.

### 2. Generate local configuration

~~~powershell
.\dev.ps1 setup
~~~

This creates gitignored local environment files and a localhost development certificate. It does not overwrite existing local configuration.

### 3. Start BusinessOS

~~~powershell
.\dev.ps1 start
~~~

On first start, the helper starts SQL Server and Qdrant, checks and applies pending EF Core migrations to the isolated **BusinessOS_DockerDev** database, and then starts the API and Angular containers.

### 4. Open the application

| Service | Local URL |
|---|---|
| Angular frontend | http://127.0.0.1:4200 |
| ASP.NET Core API | http://127.0.0.1:5162 |
| Scalar API reference | http://127.0.0.1:5162/scalar |
| Qdrant dashboard | http://127.0.0.1:6333/dashboard |

An OpenAI API key is optional for starting the core application. AI features that require paid OpenAI calls remain unavailable until a valid key is configured in the ignored deploy/env/.env.dev file.

### 5. Stop the environment

~~~powershell
.\dev.ps1 stop
~~~

This stops containers but preserves database and Qdrant volumes. Do not use docker compose down -v unless you intentionally want to delete local data.

**Resource note:** The optional SQL Server container image is large. The startup script requires at least 8 GB free on the C: drive before pulling it. Allow Docker Desktop enough memory and disk space.

### Alternative: run services directly on Windows

For IDE debugging and hot reload, contributors can use Workflow A. It requires Node.js/npm and a local SQL Server Express instance; Docker runs Qdrant only. See [deploy/README.md](deploy/README.md) for exact commands and database safety notes.

For the full walkthrough, troubleshooting, architecture reading order, testing instructions, and contribution workflow, read:

- [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md)
- [Contributing Guide](CONTRIBUTING.md)
- [Deployment and local environment guide](deploy/README.md)

---

## Configuration Reference

| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | Microsoft SQL Server connection string |
| `Jwt__Key` | JWT signing secret |
| `Ai__OpenAiApiKey` | OpenAI API credential |
| `Qdrant__Host` | Qdrant server hostname |
| `Qdrant__Port` | Qdrant gRPC port |

Keep environment-specific configuration outside source control.

---

## Project Goals & Future Direction

BusinessOS is an evolving project focused on bringing business software and practical AI capabilities together. See [Roadmap and Implementation Status](docs/ROADMAP_AND_STATUS.md) for a clear distinction between capabilities present in the current code and planned work.

Areas of continued development include:

- Improving AI agent reliability and tool-selection accuracy.
- Strengthening tenant isolation and authorization.
- Improving RAG retrieval quality and grounded responses.
- Expanding business analytics and operational insights.
- Improving automated testing, observability, and deployment.
- Enhancing the overall user experience.

---

## About the Developer

BusinessOS is developed by **Ali Ahsan**, a Computer Science student and software developer interested in building scalable backend systems, full-stack applications, and practical AI-powered products.

The project reflects hands-on exploration of:

- Enterprise application architecture with ASP.NET Core.
- Multi-tenant SaaS system design.
- AI agents and tool orchestration.
- Retrieval-Augmented Generation and vector databases.
- Secure API development and backend engineering.

**Interested in collaborating, contributing, or discussing opportunities around BusinessOS and AI-powered software engineering?**

Feel free to connect.

- GitHub: [@aliahsan9](https://github.com/aliahsan9)
- LinkedIn: [Ali Ahsan](https://www.linkedin.com/in/ali-ahsan-6895a9315/)

---

## License

See the repository's [LICENSE.txt](LICENSE.txt) for licensing information.


---

## Frontend Repository

BusinessOS uses a separate Angular application for its web interface. The frontend repository contains the user-facing workspace, public pages, authentication flows, business modules, Navla assistant UI, shared components, and frontend tests.

- **Frontend:** [BusinessOS_UI — Angular Web Application](https://github.com/aliahsan9/BusinessOS_UI)
- **Backend/API:** [BusinessOS — ASP.NET Core Backend](https://github.com/aliahsan9/BusinessOS)

The two repositories are designed to work together: the Angular application communicates with the BusinessOS API for authenticated business operations, tenant-scoped data, and real-time notifications. For a contributor setup walkthrough, see [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md).

To explore, run, or contribute to the frontend, visit the **BusinessOS_UI** repository:

**https://github.com/aliahsan9/BusinessOS_UI**

---

## Marketing Module

The backend includes a tenant-scoped Marketing API for brand profiles, campaigns, content workflows, approval, scheduling, research notes, policy metadata, and operational analytics.

- **API base:** `/api/v1/marketing`
- **Persistence:** SQL Server through the existing EF Core `BusinessOSDbContext`.
- **Security:** JWT authentication, existing Nalva permissions, and tenant-scoped query filters.
- **Workflow:** draft → review → approved → locally scheduled.
- **Provider limitations:** scheduling currently persists a local job only. Social-platform publishing, provider account discovery, external performance metrics, and marketing asset adapters are not represented as implemented capabilities.

See [Marketing module documentation](docs/Marketing.md) for endpoints, migration instructions, authorization, and current limitations.
