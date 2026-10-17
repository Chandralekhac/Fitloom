# Fitloom — Complete Development Architecture

**Document type:** Engineering architecture and implementation reference  
**Status:** Initial architecture baseline; update through documented decisions  
**Product:** AI-assisted custom clothing, with standard retail commerce as a later module.

---

## 1. Architecture objectives

The architecture should support a maintainable MVP that can grow without premature infrastructure complexity.

Primary objectives:
- Deliver the custom-clothing workflow first.
- Keep frontend, API, domain rules, and persistence responsibilities clear.
- Use a relational database for transactional product data.
- Make AI and file-storage providers replaceable through interfaces.
- Validate all important inputs on the server.
- Protect body measurements, photos, design history, and account data.
- Support automated tests, local development, and repeatable deployment.
- Prefer a modular monolith until evidence justifies separating services.

Non-goals for the initial implementation:
- Microservices.
- Kubernetes.
- A separate Python AI backend.
- Event streaming infrastructure.
- Advanced distributed caching.
- Full marketplace and payment functionality in the first vertical slice.

## 2. Chosen technology stack

| Layer | Decision | Notes |
|---|---|---|
| Frontend | React + TypeScript + Vite | Single-page web application; responsive UI |
| Backend | ASP.NET Core Web API, .NET 10, C# | REST-style JSON API |
| API documentation | OpenAPI/Swagger in development | Avoid exposing development tooling publicly without review |
| ORM | Entity Framework Core 10.0.13 | Migrations are the canonical schema history |
| Database provider | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.x | Compatible with EF Core 10 |
| Database | PostgreSQL | Local development first; production hosting selected later |
| Configuration/secrets | ASP.NET Core configuration + .NET User Secrets locally | Use managed secrets in deployed environments |
| Source control | Git | Commit coherent checkpoints; keep secrets out of history |
| Frontend API access | Typed TypeScript service layer | Keep fetch/HTTP details out of page components |
| Testing | xUnit for backend unit tests; frontend test tooling chosen with project setup | Add unit/integration/E2E coverage incrementally |

Keep related EF Core runtime, design, and provider package versions on compatible major versions. When possible, align exact patch versions to reduce confusion. Inspect the existing `.csproj` and restore/build output before changing package versions.

## 3. High-level system diagram

```mermaid
flowchart TD
    User[Customer / Tailor] --> UI[React + TypeScript UI]
    UI -->|HTTPS JSON API| API[ASP.NET Core Web API]
    API --> App[Application / Use-case logic]
    App --> Domain[Domain models and rules]
    App --> Data[EF Core DbContext / repositories when useful]
    Data --> DB[(PostgreSQL)]
    App -. future interface .-> AI[AI preview provider]
    App -. future interface .-> Files[Private object/file storage]
    App -. future integration .-> Notify[Email / notifications]
```

For the first vertical slice, only the React UI, ASP.NET Core API, application validation, EF Core, and PostgreSQL need to work. The AI, file-storage, and notification integrations are future dependencies.

## 4. Repository and folder structure

Target structure:

```text
C:\Users\Chandralekha\Fitloom\
├── plan.md
├── architecture.md
├── README.md
├── .gitignore
├── frontend\
│   ├── package.json
│   ├── vite.config.ts
│   ├── tsconfig.json
│   └── src\
│       ├── app\
│       ├── components\
│       ├── pages\
│       ├── services\
│       ├── types\
│       └── styles\
└── backend\
    └── Fitloom.Api\
        ├── Controllers\
        ├── DTOs\
        ├── Models\
        ├── Services\
        ├── Data\
        ├── Migrations\
        ├── Properties\
        ├── Program.cs
        ├── appsettings.json
        └── Fitloom.Api.csproj
```

Guidance:
- Keep `plan.md` and `architecture.md` at the repository root.
- Keep frontend and backend as separate applications in one repository for now.
- Do not create folders solely to match this diagram if there is no code for them yet.
- Avoid a generic repository abstraction over every EF operation by default; add abstractions where they clarify domain logic or make a dependency replaceable.
- Keep request/response DTOs separate from EF entities so the public API is not tied directly to the database model.

## 5. Backend layering and responsibilities

### Controllers / API endpoints

Responsibilities:
- Define HTTP routes and methods.
- Bind request DTOs.
- Invoke application/service logic.
- Return correct HTTP status codes and response DTOs.
- Avoid embedding database queries and complex business rules directly in controllers.

### DTOs

Responsibilities:
- Define API input/output shapes.
- Enforce or support request validation.
- Avoid exposing internal database properties unintentionally.
- Use explicit DTOs for create/update requests and response models.

### Models / domain

Responsibilities:
- Represent domain concepts and rules.
- Avoid depending on HTTP or UI concerns.
- Use clear names and explicit status transitions when workflows become more complex.

### Services / application use cases

Responsibilities:
- Coordinate domain behavior and persistence.
- Enforce business rules that span multiple entities.
- Call future AI/file/payment/notification interfaces.
- Avoid leaking provider-specific behavior into controllers.

### Data

Responsibilities:
- Hold `FitloomDbContext` and EF Core configuration.
- Configure database mappings and constraints.
- Apply schema migrations.
- Use async database APIs and cancellation tokens where appropriate.

### Program.cs

Responsibilities:
- Register controllers, Swagger/OpenAPI, database context, CORS, and dependency injection.
- Configure middleware in the correct order.
- Keep application behavior out of the startup file except for small configuration decisions.

## 6. Initial implementation contract

### Health endpoint

`GET /health`

Purpose: verify that the API process is responding. Do not return connection strings, environment secrets, or internal exception details. If dependency health is added, distinguish liveness from readiness.

### Create design

`POST /api/designs`

Request DTO:

```json
{
  "description": "A dark green festive outfit with a simple neckline"
}
```

Successful response: `201 Created`.

```json
{
  "id": 1,
  "description": "A dark green festive outfit with a simple neckline",
  "createdAtUtc": "2026-10-16T12:00:00Z"
}
```

The returned ID and timestamp are examples. The database/server generates actual values.

Behavior:
- Require a non-empty description.
- Trim leading/trailing whitespace.
- Enforce a maximum length of 2,000 characters at the API layer.
- Persist the record before returning success.
- Return `201 Created` and a location URL when practical.
- Return a clear `400 Bad Request` for invalid input.
- Do not return stack traces or database errors to clients.

### List designs

`GET /api/designs`

For the local initial slice, return saved designs. Before a multi-user release, add authentication/authorization, user scoping, pagination, ordering, and response limits. Do not expose all customers' designs through a public endpoint.

### Retrieve a design by ID

`GET /api/designs/{id}`

This supplementary route supports the `Location` returned by `POST /api/designs`. It is for the local single-user slice; add user scoping and authorization before real customer data is exposed.

## 7. Initial data model

### Design entity

Initial fields:
- `Id`: integer primary key, database generated.
- `Description`: required text.
- `CreatedAtUtc`: UTC creation timestamp.

Initial PostgreSQL mapping:
- `Id` → integer identity primary key.
- `Description` → `text NOT NULL`.
- `CreatedAtUtc` → `timestamp with time zone NOT NULL`, written as UTC.

Use EF Core migrations as the only canonical schema history. Do not create a parallel manual schema script that can drift from migrations.

### Future domain concepts — add only when their use cases are being implemented

- Customer/account and roles.
- Design and design versions.
- Measurement profile, measurement set, individual values, unit, capture method, verification status, and timestamp.
- Private reference assets and generated preview assets.
- Preview job/provider status and cost metadata.
- Tailor/business profile and handoff record.
- Order and production status.
- Standard products, variants/sizes, inventory, cart, checkout, payment, and fulfilment.
- Audit events for sensitive or important actions.

Avoid storing redundant copies of the same information without a retention or versioning reason. For measurements and design approvals, versioning may be important because the values used for one order must remain traceable.

## 8. Frontend architecture

### Pages

Pages represent route-level screens and compose components/services. Initial page: a simple design-description form and saved-result state.

### Components

Reusable presentation elements such as form fields, validation messages, loading indicators, preview cards, and confirmation dialogs. Components should not independently invent API URLs or duplicate validation rules.

### Services

Keep API communication in a small service layer, for example:
- `designService.createDesign(request)`
- `designService.getDesigns()`

The service layer should:
- Use a single configured API base URL.
- Serialize and parse typed DTOs.
- Handle non-success HTTP status codes consistently.
- Avoid logging private user descriptions or credentials.
- Support cancellation/timeouts where appropriate.

### Types

Define TypeScript request/response types corresponding to API DTOs. These types improve compile-time safety but do not replace server-side validation.

### UI behavior

For each form or asynchronous operation, provide:
- Initial state.
- Input validation.
- Submitting/loading state.
- Success state.
- Recoverable error state.
- Empty state where applicable.
- Accessible labels and keyboard behavior.

Never place database credentials or provider secrets in frontend environment variables. Anything shipped to the browser must be treated as public.

## 9. Configuration and secrets

### Local development

- Use `appsettings.json` only for non-secret defaults.
- Use .NET User Secrets for local connection strings and provider API keys.
- Keep `.env.local` and other local environment files out of Git.
- Do not paste output containing passwords into chat, tickets, screenshots, or source control.

Example connection-string key (placeholder only):

```text
ConnectionStrings:FitloomDb
```

Example shape, not a real password:

```text
Host=localhost;Port=5432;Database=fitloom_dev;Username=postgres;Password=<local-password>
```

### Deployed environments

Use the hosting platform's managed secret/configuration service. Use separate credentials and databases per environment. Grant the application only the database permissions it needs. Avoid using a PostgreSQL superuser account for the deployed application.

## 10. Database and migration workflow

1. Change the entity/configuration in code.
2. Build the backend.
3. Generate a named EF Core migration.
4. Inspect the migration for unintended schema changes.
5. Apply it to the development database.
6. Test the affected API behavior.
7. Commit entity/configuration and migration together.
8. Apply production migrations only through a deliberate deployment process after backup/rollback review.

Do not manually edit the production database schema outside this workflow except for a documented emergency repair. Do not run destructive migrations against production without an approved recovery plan.

## 11. CORS, API, and HTTP behavior

- Configure CORS to permit only known frontend origins for each environment.
- Do not use a permissive wildcard policy with credentials.
- Use HTTPS outside local development.
- Return suitable status codes and a consistent validation/error shape.
- Do not expose exception details in production responses.
- Add request size limits and timeouts appropriate to the endpoint.
- Add pagination to list endpoints before data grows or multi-user access is enabled.
- Consider rate limiting for costly or publicly accessible endpoints, especially AI generation and uploads.

## 12. Authentication and authorization evolution

Authentication is not required for the first local vertical slice. Before real customer data is available to multiple users:

- Select an identity approach based on the target audience and deployment needs.
- Require authentication for private design and measurement endpoints.
- Apply authorization on the server for every record access.
- Use role/permission checks for tailor and admin actions.
- Ensure a customer cannot retrieve another customer's data by changing an ID.
- Protect file downloads with authorization or short-lived signed URLs.
- Add session/token lifecycle, account recovery, and account deletion behavior.

Hiding a button in the frontend is not authorization. Enforce access rules in the backend.

## 13. AI preview integration architecture (future)

Do not couple the core design domain directly to a single AI vendor. Introduce an interface when the preview proof of concept is approved, for example a service responsible for submitting a preview request and retrieving its status/result.

Responsibilities:
- Convert the approved design brief into a provider request.
- Validate and minimize the inputs sent to the provider.
- Track pending, completed, and failed jobs.
- Handle asynchronous callbacks/polling, timeouts, retries, rate limits, and provider errors.
- Store provider identifiers and usage/cost metadata where necessary.
- Store generated assets in private storage with access controls.
- Allow the provider to be changed without changing API contracts unnecessarily.

Product constraints:
- Preserve the user's original description and approved design brief.
- Make generated previews clearly illustrative.
- Do not promise exact garment fit, fabric drape, stitching, or physical appearance.
- Obtain appropriate consent before sending photos or measurements to a provider.
- Review provider retention, training use, regional processing, licensing, and privacy terms.
- Add cost ceilings and abuse controls before public access.

## 14. File and image storage (future)

When uploads/previews are introduced:
- Prefer private object storage over storing large image blobs directly in relational tables.
- Store metadata, ownership, content type, size, checksum, and storage reference in PostgreSQL.
- Validate file type using content inspection, not only filename extension.
- Enforce size and count limits.
- Use randomized storage keys; do not trust client-supplied paths.
- Scan or moderate uploads where the risk and provider capabilities warrant it.
- Restrict access and use short-lived download URLs where appropriate.
- Define retention/deletion behavior for originals, generated previews, and backups.
- Avoid public buckets and avoid putting personal images in logs.

## 15. Tailor handoff architecture (future)

The handoff should be a versioned package of approved data rather than a live view of mutable draft fields. It may include:
- Approved design brief and version.
- Approved preview reference(s).
- Measurement values, units, capture method, and verification status.
- Customer notes and tailor questions.
- Approval and handoff timestamps.
- Handoff state and audit history.

Only share after the customer approves the handoff. Enforce server-side authorization and retain enough history to understand which approved design and measurements were used for an order.

## 16. Standard retail and payment architecture (future)

When standard clothing is prioritized:
- Model products separately from product variants such as size/color.
- Store money as decimal/minor-unit values with an explicit currency; never use floating-point for price calculations.
- Recalculate totals and validate inventory on the server.
- Keep cart and order concepts separate.
- Use a reputable payment provider; do not store raw payment-card data.
- Verify webhook signatures and process payment events idempotently.
- Model payment status separately from order fulfilment status.
- Handle duplicate callbacks, abandoned checkout, failed payment, refunds, and inventory races.
- Record immutable order-line snapshots so a later product price/name change does not rewrite purchase history.

## 17. Error handling and observability

### Error handling

- Return client-safe validation messages.
- Log unexpected server errors with a correlation/request ID.
- Do not return stack traces, SQL text, secrets, or internal paths to clients.
- Distinguish validation errors, missing resources, authorization failures, dependency failures, and unexpected errors.
- Keep original design data safe if an optional AI provider fails.

### Observability

Add incrementally:
- Structured logs.
- Correlation IDs across frontend/API logs where feasible.
- Health and readiness checks.
- Error-rate and latency monitoring.
- AI provider success rate, latency, and cost metrics if AI is introduced.
- Database backup/restore verification.

Do not log raw body measurements, private images, passwords, access tokens, or full connection strings.

## 18. Testing architecture

### Backend

- Unit tests for validation and domain rules.
- Integration tests for API + PostgreSQL behavior.
- Tests for HTTP status codes, DTOs, and persistence.
- Tests for authorization when accounts are introduced.
- Tests for provider failure/retry behavior when AI integrations exist.

### Frontend

- Component tests for form validation and loading/error states.
- Service tests for HTTP error handling.
- End-to-end tests for create design → saved response.
- Later, tests for upload, preview approval, handoff, and checkout journeys.

### Human evaluation

Automated tests cannot establish whether a garment preview looks convincing or measurements are accurate enough for tailoring. Use a documented evaluation protocol with consenting participants and tailor feedback, and record limitations and failure cases.

## 19. Deployment and environments

Recommended progression:
1. Local developer environment.
2. Staging/test environment with non-production data.
3. Production environment after a pilot readiness review.

Deployment principles:
- Keep configuration environment-specific.
- Use HTTPS and correct CORS origins.
- Keep secrets out of source control and frontend bundles.
- Use automated build/test checks in CI.
- Back up PostgreSQL and test restores.
- Apply migrations deliberately.
- Monitor errors, latency, uptime, and costs.
- Document rollback and incident procedures.

Cloud vendor selection is intentionally open until expected traffic, budget, region, privacy requirements, and operational needs are clearer.

## 20. Architecture decision log

Record important decisions here with date, context, decision, alternatives, and consequences.

| Date | Decision | Reason / consequences |
|---|---|---|
| 2026-10-16 | Modular monolith for initial product | Keeps deployment and debugging manageable while the product and customer needs are being validated. |
| 2026-10-16 | React + TypeScript + Vite frontend | Fast, typed frontend development and a clear API boundary. |
| 2026-10-16 | ASP.NET Core Web API on .NET 10 | Establishes a C# backend for API and business rules. |
| 2026-10-16 | PostgreSQL + EF Core + Npgsql | Relational persistence with migrations and typed data access. |
| 2026-10-16 | EF Core migrations are canonical schema history | Avoids drift between code and manually maintained SQL schema scripts. |
| 2026-10-16 | Build a design-description vertical slice first | Proves frontend/API/database connectivity before adding higher-risk AI and measurement work. |
| 2026-10-17 | Use database-generated integer design IDs and keep descriptions as PostgreSQL `text` | Matches the initial data contract; the API enforces the documented 2,000-character limit. The alignment migration preserves existing descriptions and timestamps but regenerates IDs; there are no dependent tables in the initial slice. |
| TBD | Authentication provider | Decide before multi-user private data is exposed. |
| TBD | Hosting provider | Decide after budget, region, privacy, and operating needs are clear. |
| TBD | AI preview provider | Decide after a measured proof-of-concept comparison. |
| TBD | File/object storage provider | Decide before accepting reference images or generated preview assets. |
| TBD | Payment provider | Decide before implementing commerce. |

## 21. Change-control process

When a new feature or technology is proposed:
1. Identify the user problem it solves.
2. Check whether it is already in `plan.md`.
3. Estimate impact on privacy, security, cost, complexity, and delivery.
4. Decide whether it belongs in the current phase or a later phase.
5. If accepted, update the plan and this architecture document before implementation where the change is architectural.
6. Record the reason in the decision log.
7. Implement in small, testable steps.

Do not silently replace the agreed stack or introduce infrastructure that the current product does not need.

## 22. Current implementation state and next steps

Known state as of 2026-10-17:
- Root project folder: `C:\Users\Chandralekha\Fitloom`.
- Backend project: `backend\Fitloom.Api\Fitloom.Api.csproj`.
- .NET SDK 10.0.402 and runtime 10.0.13 verified.
- Project references include EF Core Design/Relational 10.0.13, Microsoft.OpenApi 2.7.5, Npgsql EF Core PostgreSQL 10.0.3, and Swashbuckle.AspNetCore 10.0.0.
- React + TypeScript + Vite frontend and ASP.NET Core API are implemented. The backend has a design entity/context, EF Core migrations, request validation, Swagger, `GET /health`, and create/list/get design endpoints.
- EF Core migrations are applied explicitly with the pinned local `dotnet-ef` tool; API startup does not make schema changes.
- CORS permits only configured exact frontend origins. Local Vite development uses the same-origin API proxy.
- Backend xUnit tests cover design creation, whitespace trimming, generated IDs, retrieval/listing, and request validation.
- Frontend lint/build and backend build/unit tests pass. The complete create/read/list/validation flow was smoke-tested through Vite against a disposable PostgreSQL instance.
- A `ConnectionStrings:FitloomDb` User Secret key exists, but the configured value failed PostgreSQL authentication when checked. Its value was not displayed. The `fitloom_dev` database and its schema therefore remain unverified; do not apply migrations until credentials and current schema are confirmed.
- The migration chain retains the original initial migration and adds a schema-alignment migration. If the initial UUID schema has already been applied, the alignment migration preserves descriptions and timestamps while assigning new integer IDs; back up the database before applying it.
- A Docker PostgreSQL setup is provided; it requires a private password in an ignored `.env` file. Docker Desktop was unavailable during verification.
- This workspace is not currently a Git repository.

Next implementation sequence:
1. Correct the local `ConnectionStrings:FitloomDb` User Secret privately and verify it without printing its value.
2. Confirm that `fitloom_dev` exists and inspect the current migration/schema state before applying the pending ID/text schema alignment.
3. Apply migrations to the development database and verify the API using Swagger and the frontend.
4. Decide whether and when to initialize Git; do not commit secrets.

The current implementation state must be verified from the repository before executing commands. Never assume a command succeeded unless its output confirms it.
