# Fitloom

Fitloom is a garment-design MVP built as a modular monolith. Follow the root [architecture.md](architecture.md) and [plan.md](plan.md) as the project sources of truth.

Phase 2 adds capture-readiness contracts, capture-session provenance, a configurable measurement catalogue, manual-measurement correction history, and explicit automatic-processing abstention. A validated 3D reconstruction and body-measurement model is not yet installed; the camera flow does not calculate measurements. See [the implementation status](docs/PHASE_2_IMPLEMENTATION_STATUS.md).

The frontend includes a sample custom-fit and ready-to-wear catalogue, garment detail and gallery, an opt-in four-angle camera positioning flow, reviewable measurements saved through the backend, and a post-save garment reference with the measurement summary. The camera does not calculate measurements; the user enters or confirms every value. Four camera frames remain in memory only until leaving the capture screen and are never uploaded or persisted. Automatic camera estimates are unavailable until a Fitloom-owned model is supplied and validated. The post-save garment reference is not a photo-based virtual try-on and does not predict fit or appearance. Measurement values are stored in PostgreSQL only after user review and adult self-consent, under a randomly generated anonymous profile protected by a browser-held access token; there are no accounts, recovery, or cross-device sync. Under-18 saving/capture is unavailable until verified guardian consent can be supported. This prototype profile is not a production authentication system. Existing user-provided Lehenga and Standard Fit images are displayed only in their corresponding categories; image files are not added or downloaded by the app. Standard Fit references require selecting a demo size (XS–XXL) before adding to the session-only bag; those sizes are not backed by product size charts or inventory. The demo bag supports variant-specific line items, quantities, and removal in current app state, but does not persist after refresh or support checkout. AI image generation is not connected. Catalogue inventory, correction notes, and tailor drafts are local prototype state. The prototype has no user accounts or private design journals, so design descriptions sent to the API are not account-private. Product availability, prices, fit and garment illustrations are not verified or connected to checkout.

The existing image inventory and its outstanding permission metadata are documented in [the image inventory](frontend/public/images/ethnic-wear/SOURCES.md). The [validation protocol](docs/validation/VALIDATION_PROTOCOL.md) separates preview evaluation from real measurement/garment-fit validation; its templates contain no fabricated scores or participant data.

In a production e-commerce setup, product/catalogue records carry stable IDs, variants, prices, stock and image URLs; images are usually served from object storage/CDN, and a server-side cart/order API validates price and availability. The local `public/images` assets are only for this prototype and are not a production product catalogue.

The read-only product catalogue API and planned S3/CloudFront image configuration are documented in [docs/product-catalogue.md](docs/product-catalogue.md). The frontend remains on its local reference catalogue until production image delivery and real product data are configured.

## Prerequisites

- .NET 10 SDK
- Node.js 20.19+ or 22.12+
- Docker with Docker Compose, or a local PostgreSQL 16 instance

## Run locally

1. Copy `.env.example` to `.env` and set a private local PostgreSQL password in `.env`. The Compose file requires `POSTGRES_PASSWORD`; do not commit `.env`.

2. Start PostgreSQL from the project root:

   ```powershell
   docker compose up -d db
   ```

3. Set the local API connection string in .NET User Secrets, using the same password:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:FitloomDb" "Host=localhost;Port=5432;Database=fitloom;Username=fitloom;Password=<your-local-password>" --project backend\Fitloom.Api
   ```

   Replace the placeholder locally. Do not share the resulting secret or commit it.

4. Restore the local EF Core command-line tool and apply migrations to the development database:

   ```powershell
   dotnet tool restore
   dotnet ef database update --project backend\Fitloom.Api
   ```

   The schema-alignment migration preserves existing descriptions and timestamps but assigns new integer IDs. Back up an existing development database first. Inspect its schema and migration history before applying migrations.

5. Start the API:

   ```powershell
   dotnet run --project backend\Fitloom.Api --launch-profile http
   ```

   Swagger UI is available at <http://localhost:5000/swagger>.

6. Install frontend dependencies and start Vite in another terminal:

   ```powershell
   cd frontend
   npm install
   npm run dev
   ```

   Open the local URL printed by Vite. Its development server proxies `/api` requests to the API on port 5000.

Swagger UI is available at <http://localhost:5000/swagger>, and `GET /health` checks that the API is responding. The Vite development server proxies `/api` requests to the API on port 5000. In deployed environments, set `Cors:AllowedOrigins` to the exact frontend origins. Do not use a wildcard.

Run backend unit tests from the project root with `dotnet test backend\Fitloom.Api.Tests`.

Run frontend checks from `frontend` with `npm run lint`, `npm test`, and `npm run build`. Apply pending PostgreSQL schema changes with `dotnet ef database update --project backend\Fitloom.Api\Fitloom.Api.csproj` after configuring the `FitloomDb` connection string; migrations are not applied automatically. Measurement definitions and the local accuracy evaluator are documented in [docs/measurement-contract.md](docs/measurement-contract.md) and [docs/measurement-accuracy-validation.md](docs/measurement-accuracy-validation.md). Backend API integration tests use EF Core's in-memory provider; running them does not connect to PostgreSQL.
