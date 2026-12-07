# BusinessOS — Product Overview

## Product vision

BusinessOS aims to give a small business or one-person company one place to manage its operations and supervise AI employees. The platform combines conventional business records and workflows with an AI assistant that can retrieve context, invoke approved business tools, and coordinate multi-step work.

It is not simply an LLM chat interface. Business data remains in the application database, business rules remain in backend services, and the model is not an authorization authority.

## Who it is for

- Freelancers and independent operators.
- Small businesses and agencies.
- Founders who need visibility across sales, inventory, finance, projects, and customer operations.
- Teams that want to delegate bounded, reviewable tasks to AI employees.

## Current product areas

| Area | What the current codebase provides |
|---|---|
| Organization and tenancy | Tenant records, tenant-aware user context, tenant settings, onboarding, subscription and usage records. |
| Identity and access | ASP.NET Identity, JWT sessions, roles, permissions, and server-side permission checks. |
| Customers and suppliers | Customer and supplier records and related business operations. |
| Catalog and inventory | Products, categories, stock levels, stock transactions, inventory summaries, and purchase recommendations. |
| Sales and orders | Quotations, sales/orders, order items, invoices, and payments. |
| Procurement | Suppliers, purchases, purchase items, purchase-order-related agent tools and operations. |
| Finance | Expenses, expense categories, invoices/payments, finance summaries, and reports. |
| Work management | Projects, tasks, activities, notifications, and dashboard insights. |
| AI and knowledge | AI conversations, employee personas, tool execution, workflow runs/steps, document context, embeddings, and Qdrant retrieval. |
| Operations | Audit history, billing/subscriptions, settings, reporting, health checks, logging, and SignalR notifications. |

For exact details, use the endpoint and entity catalogs linked from [the documentation index](README.md). Some screens and roadmap concepts may be ahead of the backend implementation; confirm the API contract before assuming a workflow is complete.

## AI employee model

An AI employee is a configured persona with a stable key, role title, specialty, language, active state, and allowed tool set. The system catalog provides defaults; a tenant can create an override without modifying the shared profile.

An agent request can pass through:
1. User authentication and tenant resolution.
2. Persona resolution for the selected employee.
3. Intent/context analysis and planning.
4. Retrieval of relevant business context and conversation memory.
5. Tool selection and server-side authorization checks.
6. Risk classification and explicit confirmation for mutating tools.
7. Tool execution, workflow progress persistence, and audit/observability logging.
8. A grounded response to the user.

The current runtime supports chat, streaming, tool execution, and persisted multi-step workflow runs. Do not assume every specialist department, autonomous scheduler, external connector, or inter-agent delegation feature is already complete.

## Safety and human supervision

- User RBAC permissions remain mandatory.
- Each employee has a tenant-specific tool allowlist.
- The server—not the prompt—enforces tool permissions.
- Unknown tools default to Critical risk.
- Mutating tools require explicit confirmation.
- Action proposals support review/decision and a separate execution step.
- Financial, inventory, identity, and external communication actions should be treated as high-impact and reviewed against the current policy.

## One-person-company target experience

The intended experience is one founder workspace where a person can:
- see the health of the business and work requiring attention;
- delegate well-scoped tasks to AI employees;
- review proposed actions and approve or reject them;
- inspect workflow history, tool results, and audit records;
- retain ownership of decisions involving money, customer commitments, access, or irreversible changes.

These are product goals, not a claim that every target workflow is already implemented.

## Repository boundaries

- Backend and API: [BusinessOS](https://github.com/aliahsan9/BusinessOS)
- Angular frontend: [BusinessOS_UI](https://github.com/aliahsan9/BusinessOS_UI)

The two projects must evolve together through versioned API contracts and shared definitions of permissions, tenancy, and workflow states.

## Related docs

- [Architecture](Architecture.md)
- [Agent Workforce](AGENT_WORKFORCE.md)
- [Technology Stack](TECHNOLOGY_STACK.md)
- [Roadmap and Status](ROADMAP_AND_STATUS.md)
