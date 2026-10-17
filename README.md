# Fitloom

Fitloom is a garment-design MVP built as a modular monolith. Follow the root [architecture.md](architecture.md) and [plan.md](plan.md) as the project sources of truth.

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
   dotnet user-secrets set "ConnectionStrings:FitloomDb" "Host=localhost;Port=5432;Database=fitloom_dev;Username=fitloom;Password=<your-local-password>" --project backend\Fitloom.Api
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
