# Fitloom — Complete Product Development Plan

**Document type:** Product and engineering delivery roadmap  
**Status:** Living source of truth  
**Current implementation stage:** Phase 2 foundations implemented; validated 3D reconstruction and accuracy evidence remain incomplete
**Primary goal:** Build, validate, launch, and iteratively grow Fitloom, an AI-assisted custom-clothing product.

**Current implementation note:** The frontend includes a mobile-first home/catalogue flow, existing user-provided Lehenga image references and a written design brief backed by the existing design API, session-only measurement and tailor-draft flows, and a design journal. The provided Lehenga images are only assigned to the Lehenga category; source/licence metadata was not included and permission must be confirmed before public release. The prototype has no private user journals; measurements and correction notes are session-only and unverified. AI image generation, payments, real booking, and measurement persistence/verification are not implemented. Sample catalogue content is not current inventory. The Day 3 screens have not been verified against Figma source assets because no export was available in the workspace. Preview/fit evidence templates and limitations are documented in `docs/validation/`. The user's separate database script is not part of this implementation or validation.

---

## 1. Purpose and rules of this plan

This document describes the full development journey, from discovery through production launch and later product expansion. Daily task lists are derived from this roadmap; they do not replace it.

### Working rules

1. Build in small, demonstrable increments. Every phase should end with a verifiable result.
2. Do not add features merely because they sound useful. Record proposed changes and evaluate them against user evidence, product value, cost, privacy, and schedule.
3. Keep `architecture.md` aligned with the actual implementation. If a technical decision changes, update the architecture document and record why.
4. Inspect the existing repository and environment before creating, replacing, or installing anything.
5. Do not put passwords, API keys, connection strings containing passwords, or customer data in source control.
6. Prefer a working vertical slice over isolated code that cannot be exercised end to end.
7. Treat AI-generated garment previews as visual aids, not proof of fit or a guaranteed representation of the final physical garment.
8. Treat camera-derived body measurements as estimates until validated against appropriate measurement references and real tailoring outcomes.
9. Keep custom clothing as the first and primary product path. Standard retail clothing is a later workstream unless validation changes that priority.
10. Do not claim a milestone is complete until its acceptance criteria have been tested.

## 2. Product vision

Fitloom helps customers express the garment they want, understand how a proposed design may look on them, capture or provide measurements, and share an approved design package with a tailor or clothing business.

The intended product has two customer-facing paths:

### A. Custom clothing — primary path

1. Customer starts a custom design.
2. Customer describes the garment in their own words and, where supported, provides reference images.
3. Fitloom captures the design requirements and turns them into a structured design brief.
4. Customer provides measurements or completes a guided measurement workflow.
5. Fitloom creates a visual preview using an appropriate image-generation or virtual-try-on capability.
6. Customer reviews the preview, requests changes, and approves the design brief.
7. Fitloom creates a structured handoff containing the approved design, measurements, notes, and references.
8. A participating tailor or business reviews the handoff and confirms whether it can be produced, including any required clarification or in-person measurement.
9. Later releases may add order tracking, payments, tailor discovery, and production status.

### B. Standard clothing — later path

1. Customer browses a catalogue of available products.
2. Customer chooses a product and fixed size.
3. Customer adds it to a cart.
4. Customer checks out through a supported payment and fulfilment flow.
5. Customer can view order status and relevant support information.

The standard path is intentionally not part of the first technical vertical slice.

## 3. Initial users and business assumptions to validate

Potential users include:

- Customers who want custom-fitted or personalized clothing.
- Tailors and boutiques that take custom orders.
- Clothing brands that want a customer design intake or fit-preview workflow.
- Later, standard-clothing shoppers and retail sellers.

Potential payers could include customers paying for a garment, tailors paying for workflow/software value, brands paying for a business tool, or a commission-based model. These are hypotheses, not settled decisions. Validate them through interviews, pilot usage, and willingness-to-pay tests before committing to a business model.

## 4. Scope strategy

### First end-to-end engineering milestone

A user enters a garment description in a React frontend. The frontend sends it to an ASP.NET Core API. The API validates the request, stores it in PostgreSQL through Entity Framework Core, and returns the saved record. The frontend displays the saved result.

This small vertical slice proves the core web/API/database connection before the product adds complex measurement and AI integrations.

### Explicitly out of the first vertical slice

- Camera-based body scanning or automatic measurements.
- AI image generation or virtual try-on.
- Authentication and multi-role authorization.
- Tailor marketplace, messaging, and production management.
- Cart, checkout, payments, shipping, and returns.
- Microservices, Kubernetes, and a separate Python AI service.

These are future capabilities, not forgotten features. They should be added only in the phases below when prerequisites and validation are ready.

## 5. Development phases and acceptance criteria

Phase durations are estimates, not promises. Work proceeds based on evidence and actual progress rather than calendar dates alone.

### Phase 0 — Development environment and repository

**Goal:** Establish a repeatable local development setup.

Tasks:
- Confirm Git repository and root folder.
- Create and maintain `plan.md`, `architecture.md`, and `README.md`.
- Verify .NET SDK and runtime.
- Create/verify the ASP.NET Core Web API project.
- Create/verify React + TypeScript + Vite frontend.
- Install PostgreSQL and pgAdmin if not already installed.
- Create a local development database.
- Configure .NET User Secrets for local connection strings.
- Add `.gitignore` entries for build output, dependencies, local environment files, and secrets.
- Verify Git status and make an initial checkpoint commit when appropriate.

Acceptance criteria:
- Backend builds successfully.
- Frontend starts locally.
- PostgreSQL is reachable and the development database exists.
- No credentials are committed.
- A new developer could follow the README to reproduce the setup.

### Phase 1 — Problem and market validation

**Goal:** Confirm the problem is important enough to solve before investing heavily in complex engineering.

Tasks:
- Interview target customers and tailors/boutiques.
- Ask about current custom-order intake, measurement collection, rework, customer expectations, and communication gaps.
- Document current alternatives and competitor workflows.
- Identify the first narrow user segment and first use case.
- Test whether users value a design preview, measurement workflow, tailor handoff, or another part most.
- Ask about willingness to pay and who would pay.
- Record evidence, contradictions, and open questions.

Deliverables:
- Interview notes without unnecessary personal data.
- Problem statement and primary user persona.
- Competitor and alternatives comparison.
- Prioritized assumptions and risks.
- Decision to proceed, revise, or stop.

Acceptance criteria:
- The problem is described using evidence from real conversations.
- A primary user segment and first use case are chosen.
- Success measures for the pilot are defined before building advanced features.

### Phase 2 — Product requirements and UX

**Goal:** Translate the validated problem into a clear, testable MVP.

Tasks:
- Write user stories and acceptance criteria.
- Map customer, tailor, and administrator journeys where relevant.
- Design wireframes and high-fidelity Figma screens.
- Define loading, empty, validation-error, API-error, and success states.
- Define the garment-description fields and supported reference-image behavior.
- Define the first measurement workflow as manual/user-provided measurements before promising camera accuracy.
- Define what the tailor receives and how approval works.
- Decide what the MVP deliberately excludes.
- Review accessibility, responsive layouts, and data-minimization requirements.

Deliverables:
- MVP scope and backlog.
- User-flow diagrams.
- Figma prototype.
- Field definitions and validation rules.
- Test scenarios and pilot success metrics.

Acceptance criteria:
- A target user can understand and navigate the prototype without developer explanation.
- Every MVP screen has defined input, output, and error behavior.
- Scope is agreed before implementing the main workflow.

### Phase 3 — Technical foundation and first vertical slice

**Goal:** Prove React → API → PostgreSQL end to end.

Tasks:
- Configure the ASP.NET Core API and local development settings.
- Register EF Core with the Npgsql PostgreSQL provider.
- Create the `Design` model/entity and `FitloomDbContext`.
- Create and apply the initial EF Core migration.
- Implement `GET /health`.
- Implement `POST /api/designs` with request validation and a `201 Created` response.
- Implement `GET /api/designs` for the initial saved-design list.
- Configure Swagger/OpenAPI for development testing.
- Configure frontend API base URL and a typed API service.
- Build a form for entering a garment description and render the saved response.
- Add basic loading and error handling.
- Test valid requests, invalid requests, database failure behavior, and frontend API failure behavior.

Deliverables:
- Working API.
- PostgreSQL schema managed by EF Core migrations.
- React page connected to the API.
- Basic automated tests for validation and persistence where practical.
- README instructions for running both apps.

Acceptance criteria:
- A garment description submitted from the UI is persisted in PostgreSQL.
- The API returns the saved identifier, description, and UTC creation time.
- Invalid input is rejected with a clear client error.
- The frontend displays success and handles failure without crashing.
- A clean build and migration workflow succeeds.

### Phase 4 — Custom design workflow

**Goal:** Capture a design request in a way a tailor can understand.

Tasks:
- Define a structured design brief: garment type, occasion, style, fabric preference, colors, fit preferences, details, and free-text description as validated by research.
- Support editing and saving drafts.
- Add reference-image upload only after file limits, validation, storage, access controls, and retention are designed.
- Keep user-entered text separate from any AI-generated structured interpretation.
- Allow users to review and correct extracted requirements.
- Track design status such as Draft, ReadyForPreview, PreviewReady, Approved, and HandedOff only when the workflow requires it.
- Add pagination and appropriate filtering if design lists grow.

Acceptance criteria:
- A user can create, edit, retrieve, and delete/archive a draft according to the chosen retention policy.
- Required fields and limits are validated by the API, not just the browser.
- A user can correct the structured brief before it is treated as approved.

### Phase 5 — Measurement workflow

**Goal:** Collect useful measurements safely without overstating automated accuracy.

Tasks:
- Work with tailors to define required measurements by garment type.
- Document units, instructions, acceptable ranges, and measurement labels.
- Start with user-entered or tailor-confirmed measurements.
- Store measurement values with units, capture method, timestamp, and verification status.
- Design consent, privacy notice, deletion, and access-control behavior before collecting sensitive body data or images.
- If testing camera-based measurement, run a separate proof of concept and compare estimates against a documented reference process.
- Test across different body shapes, heights, clothing, camera conditions, and devices where feasible.
- Record error distribution and cases where the system must ask for manual confirmation.

Acceptance criteria:
- Measurement values have clear units and provenance.
- The UI clearly labels estimated versus tailor-confirmed measurements.
- The system does not claim tailoring-grade accuracy until validated against pre-agreed tolerances.
- Users can review and correct measurements.
- Data access and deletion behavior are tested.

### Phase 6 — AI design preview proof of concept

**Goal:** Determine whether available image-generation or virtual-try-on technology can produce previews useful to the target user.

Tasks:
- Define preview quality criteria with users and tailors.
- Compare candidate APIs/models on quality, latency, cost, licensing, privacy, and integration effort.
- Create a provider abstraction so a vendor can be replaced without rewriting the whole application.
- Send only the minimum necessary prompt, reference assets, and consented inputs to the provider.
- Store provider job/status metadata and generated output references, not unnecessary duplicate sensitive data.
- Handle asynchronous processing, timeouts, provider errors, retries, rate limits, and cost limits.
- Let users compare, reject, regenerate, or request edits to previews.
- Clearly communicate that a preview may not exactly match fabric behavior, fit, construction, or the final garment.
- Test for misleading outputs, garment-detail changes, body/identity distortions, and unsupported requests.

Acceptance criteria:
- The team can measure preview usefulness, success rate, time, and cost.
- A failed provider call does not lose the user's original design brief.
- Users can distinguish an illustrative preview from a guaranteed final result.
- The selected provider meets product, privacy, legal, and cost requirements.

### Phase 7 — Tailor handoff and pilot operations

**Goal:** Make approved designs actionable for a real tailor.

Tasks:
- Create a handoff package with design brief, approved preview references, measurement values/units, notes, and version.
- Obtain customer approval before sharing the package.
- Provide a simple tailor review flow for the pilot.
- Allow the tailor to request clarification or flag infeasible requirements.
- Track handoff and review states with explicit transitions.
- Avoid exposing one customer's designs or measurements to another tailor.
- Pilot with a small, selected group and provide a manual fallback for operational issues.

Acceptance criteria:
- A tailor can understand the order without relying on hidden developer context.
- Customer approval and handoff status are recorded.
- Access controls prevent unauthorized viewing.
- Pilot feedback is captured consistently.

### Phase 8 — Beta, reliability, and security

**Goal:** Confirm that the MVP is useful, safe, and reliable enough for a controlled release.

Tasks:
- Add authentication when the chosen pilot workflow requires accounts.
- Add role-based authorization for customers, tailors, and administrators as appropriate.
- Review data minimization, consent, retention, deletion, and access logs.
- Add automated unit and integration tests for core flows.
- Add frontend component or end-to-end tests for critical user journeys.
- Test responsive layouts, accessibility basics, browser compatibility, and API error states.
- Add structured logs, correlation IDs, health checks, and monitoring without logging secrets or sensitive body/image data.
- Define backup and restore procedure for the database.
- Configure environment-specific settings and secret storage.
- Perform dependency and security checks.
- Test rate limiting and upload constraints if uploads exist.
- Define support and incident-response procedures for the pilot.

Acceptance criteria:
- Core workflows pass a documented regression checklist.
- Unauthorized access attempts are rejected.
- Backup restoration has been tested.
- Known limitations and incident contacts are documented.
- No critical security issue remains open for the planned release.

### Phase 9 — Production deployment

**Goal:** Deploy a maintainable production system.

Tasks:
- Choose hosting based on budget, region, privacy, availability, and operational ability.
- Configure separate development, staging, and production environments where feasible.
- Use managed secrets and least-privilege credentials.
- Provision PostgreSQL backups and define recovery objectives.
- Configure HTTPS, domain/DNS, CORS, and allowed origins correctly.
- Configure CI to restore, build, test, and publish artifacts.
- Run database migrations as a controlled deployment step.
- Configure logs, metrics, error alerts, uptime checks, and usage/cost monitoring.
- Perform staging acceptance testing before production release.
- Write rollback and incident procedures.

Acceptance criteria:
- Production deployment is reproducible.
- HTTPS and environment settings are correct.
- Health checks, monitoring, backups, and rollback instructions work.
- Secrets are not present in repository history or client bundles.

### Phase 10 — Launch and business validation

**Goal:** Learn whether customers use the product and whether the business can operate sustainably.

Tasks:
- Start with a limited pilot rather than an untested mass release.
- Onboard a small set of customers and tailors who agree to give feedback.
- Define a support channel and feedback cadence.
- Measure activation, design completion, preview acceptance, handoff completion, tailoring rework, repeat usage, and willingness to pay.
- Track cost per preview and support effort.
- Review results with pilot participants and prioritize fixes.
- Test pricing hypotheses and identify the buyer.
- Prepare a concise product demo and evidence-based accelerator application when appropriate.

Acceptance criteria:
- Metrics are measured rather than estimated from memory.
- The team can identify the main drop-off points and user-reported value.
- There is evidence supporting the next product and business decisions.

### Phase 11 — Standard clothing catalogue and commerce

**Goal:** Add the secondary standard-clothing path after the core custom workflow is validated or when evidence supports parallel development.

Tasks:
- Define product, variant, size, price, stock, image, and seller data models.
- Build catalogue browsing, search/filtering, product detail, and fixed-size selection.
- Implement cart persistence and price calculation on the server.
- Integrate a suitable payment provider; never store raw card details.
- Add order, payment status, cancellation/refund, and fulfilment workflows.
- Add shipping/tax rules appropriate to the launch geography.
- Add transactional email/notifications only where useful.
- Test duplicate payment callbacks, failed payments, inventory changes, and order consistency.

Acceptance criteria:
- Prices and totals are calculated server-side.
- Payment provider events are verified and handled idempotently.
- Orders cannot be marked paid based only on a frontend claim.
- Catalogue, checkout, and order history pass end-to-end tests.

### Phase 12 — Scale and ongoing improvement

**Goal:** Improve product quality and grow based on measured needs.

Possible workstreams, only when justified:
- Better measurement estimation and validation.
- Additional AI preview providers or models.
- Tailor onboarding, availability, and business dashboards.
- Customer notifications and order tracking.
- Analytics and experimentation.
- Performance improvements, caching, background jobs, and queues.
- Localization and accessibility improvements.
- Multi-brand or multi-tenant capabilities.
- More advanced recommendation or personalization features.

Do not introduce microservices or infrastructure complexity until measurable scale, team boundaries, or operational needs justify them.

## 6. Initial API and data contract

The first vertical slice uses these endpoints:

### `GET /health`

Purpose: confirm the API process is responding. A later health check may include dependency health separately; do not expose credentials or internal configuration.

### `POST /api/designs`

Request:

```json
{
  "description": "A dark green festive outfit with a simple neckline"
}
```

Successful response: HTTP `201 Created`.

```json
{
  "id": 1,
  "description": "A dark green festive outfit with a simple neckline",
  "createdAtUtc": "2026-10-16T12:00:00Z"
}
```

The timestamp above is an example only. The server generates the actual UTC value.

Validation rules for the initial slice:
- Description is required.
- Trim whitespace before saving.
- Apply a documented maximum length in the API and UI.
- Return a clear `400 Bad Request` validation response for invalid input.
- Do not return raw exception details to clients.

### `GET /api/designs`

Purpose: list saved designs for local development and the initial slice. Add pagination and authorization before exposing customer-specific data in a multi-user release.

## 7. Initial database scope

Initial `Designs` table:

| Column | Type/behavior | Rules |
|---|---|---|
| `Id` | Integer identity primary key | Generated by database |
| `Description` | PostgreSQL `text` | Required; length validated by API |
| `CreatedAtUtc` | `timestamp with time zone` | Server-generated UTC timestamp |

Use Entity Framework Core migrations as the canonical schema history. Do not maintain a second manually edited table-creation script as an alternative source of truth.

Later tables may include customer profiles, measurement sets, measurement values, design versions, reference assets, preview jobs, tailor profiles, handoffs, orders, products, variants, carts, payments, and audit events. Design those only when their workflow is being implemented; avoid speculative schema complexity.

## 8. Quality strategy

Every feature should include, where applicable:

- Happy-path test.
- Required-field and boundary validation tests.
- Unauthorized/forbidden access tests once identity exists.
- Database and provider failure behavior.
- Loading, empty, success, and error UI states.
- Responsive and accessibility checks.
- Logging that avoids sensitive content.
- Acceptance criteria demonstrated before marking the task complete.

Testing layers:
1. Unit tests for business rules and validation.
2. Integration tests for API + database behavior.
3. Frontend tests for important component behavior.
4. End-to-end tests for critical user journeys.
5. Human validation with customers and tailors for fit/preview usefulness.

## 9. Security and privacy requirements

- Use .NET User Secrets locally and a managed secret store in deployed environments.
- Never commit passwords, API keys, access tokens, or private connection strings.
- Use HTTPS in deployed environments.
- Validate input on the server and enforce upload limits if files are introduced.
- Add authentication and authorization before exposing personal designs to multiple users.
- Apply least-privilege access and avoid broad public access to files.
- Obtain appropriate consent before processing body images, measurements, or third-party AI provider requests.
- Document retention and deletion behavior for photos, previews, measurements, and accounts.
- Avoid sending sensitive data to logs or analytics by default.
- Review applicable privacy, consumer, payment, and data-protection requirements before launch.

## 10. Definition of done

A task is done only when:

- The behavior matches its acceptance criteria.
- The implementation follows `architecture.md` or the document has been updated after an approved decision.
- Validation and error states are handled.
- Relevant tests pass and the app builds.
- No secrets or unnecessary personal data are exposed.
- Documentation is updated where setup, API, schema, or behavior changed.
- The change has been reviewed and committed when appropriate.

A phase is done only when its phase-specific acceptance criteria are met and the result has been demonstrated.

## 11. Progress tracking

Keep this section current. Use `Not started`, `In progress`, `Blocked`, or `Done`; do not infer completion from elapsed time.

| Phase | Status | Evidence / next checkpoint |
|---|---|---|
| 0. Environment and repository | In progress | .NET 10, frontend dependencies/build, PostgreSQL service, and the `ConnectionStrings:FitloomDb` User Secrets key are present. The configured secret currently fails PostgreSQL authentication; verify/correct it privately and confirm the database and Git setup. |
| 1. Problem validation | Not started / update after evidence | Interviews and research evidence to be recorded. |
| 2. Requirements and UX | Not started | Define MVP and user journeys. |
| 3. First vertical slice | In progress | React form, typed API service, ASP.NET validation, EF Core entity/context, migrations, Swagger, CORS, create/read/list/health endpoints, and backend unit tests implemented. Builds/lint/unit tests and isolated PostgreSQL end-to-end smoke tests pass. Still verify the configured development database and apply migrations after its credentials/schema are confirmed. |
| 4. Custom design workflow | Not started | Start after the first slice and MVP requirements. |
| 5. Measurement workflow | Not started | Start with manual/tailor-confirmed measurements. |
| 6. AI preview POC | Not started | Select provider only after evaluation. |
| 7. Tailor handoff | Not started | Validate with pilot tailors. |
| 8. Beta, reliability, security | Not started | Use documented regression and security checklists. |
| 9. Production deployment | Not started | Select hosting when requirements and budget are clear. |
| 10. Launch/business validation | Not started | Run a measured pilot. |
| 11. Standard commerce | Not started | Secondary path; implement when prioritized. |
| 12. Scale and improvement | Not started | Driven by observed needs and metrics. |

## 12. Immediate next checkpoint

Continue from the actual local state; do not restart or recreate existing projects without checking them first.

1. Correct the local `ConnectionStrings:FitloomDb` User Secret privately; the current value did not authenticate to the running PostgreSQL server.
2. Confirm `fitloom` exists and inspect its migration/schema state before applying any migration.
3. Run the updated migration against that database after confirming it is safe to do so.
4. Start the API and frontend using the README instructions; verify Swagger, `GET /health`, design creation, list, and retrieval.
5. Confirm the repository/Git setup and keep the two root planning documents as the sources of truth.

The next daily checklist should be generated from this checkpoint and the actual state of the repository, not from the date alone.
