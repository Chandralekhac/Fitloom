# Fitloom — Day 3 Backend Implementation Plan
Date: 17 October 2026
Stack: existing ASP.NET Core + EF Core + Npgsql + PostgreSQL

## Objective
Preserve the working design-save API. Complete design retrieval and lay the API foundations for Figma flows. Do not create a second backend or overwrite current entities/migrations.

## Implementation checklist
- [x] BE-01 Inspect current Program.cs, DbContext, entities, migrations, controllers/endpoints, DTOs and connection configuration.
- [x] BE-02 Confirm existing design POST request/response; regression-test it.
- [x] BE-03 Implement `GET /api/designs` using current route conventions, newest first, DTO projection, cancellation token and empty-array response.
- [x] BE-04 Validate design descriptions (non-empty, maximum 2000 chars) and return safe error messages.
- [x] BE-05 Review proposed database schema in SQL file and reconcile it with existing EF Core tables. Keep EF Core migrations as the current application schema source of truth; the separate SQL target is not applied to it.
- [ ] BE-06 Add measurement profile DTOs and endpoints in the current architecture when corresponding entities are mapped: `POST /api/measurement-profiles`, `GET /api/measurement-profiles/{id}`, `PUT /api/measurement-profiles/{id}`. Validate positive, reasonable numeric measurements and units.
- [ ] BE-07 Add catalogue read endpoints when data is available: `GET /api/categories`, `GET /api/products?category=lehenga`, `GET /api/products/{id}`.
- [ ] BE-08 Define tailoring request endpoint `POST /api/tailoring-requests` as a draft request, not a confirmed appointment; do not promise a tailor booking without an assignment/scheduling system.
- [x] BE-09 Add integration tests for save/list, validation, and persistence; check Swagger responses. (In-memory HTTP integration tests pass; a live Swagger/database verification remains pending.)
- [x] BE-10 Review data privacy: authentication and per-user ownership are required before storing real customer measurements. Never expose other customers' data.
- [ ] BE-11 `dotnet build`, restart backend, verify records survive restart and existing frontend still saves ideas.

## API scope priorities
P0 today: inspect, preserve POST designs, implement GET designs, review DB schema.
P1 today if time: measurement DTOs/API and category read endpoints.
P2 later: real body scan processing, AI garment rendering, checkout/payment provider, tailor scheduling and identity/authentication.

## Data and security rules
- Keep images in object storage; database holds metadata and object keys.
- Never store payment card credentials.
- Avoid accepting arbitrary `user_id` as proof of identity in production.
- Restrict access to body measurements; no public user measurement endpoints.
- Use migrations and review generated SQL rather than independently applying incompatible SQL schemas.

## Definition of done
Existing save flow works; GET designs works; schema is reviewed against existing DbContext; no new build errors; future endpoints have documented DTOs and implementation order.

## Current status and database coordination
Design create/list/retrieve routes and validation are implemented. Measurements, product catalogue APIs, and tailor-request APIs remain future work; their frontend prototype flows are not persisted. The user is running the separate database script in parallel, so this implementation does not connect to PostgreSQL, execute SQL, or apply migrations. Added API integration tests replace the EF Core context with an in-memory provider.
