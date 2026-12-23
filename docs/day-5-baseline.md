# Day 5 baseline

Checked on 23 October 2026 before the Day 5 changes.

## Repository and toolchain

- Git branch: `main`.
- The worktree already contained extensive modified and untracked application, API, catalogue, image, and documentation files. Those changes were preserved.
- Backend: .NET SDK 10.0.402, ASP.NET Core / EF Core 10.
- Frontend: Node.js 24.19.0, npm 11.7.0, React 19, TypeScript 6, Vite 8.
- Baseline backend tests: `dotnet test backend\Fitloom.Api.Tests\Fitloom.Api.Tests.csproj --no-restore --verbosity minimal -p:UseAppHost=false -p:BaseOutputPath=bin_baseline\` — 18 passed.
- Baseline frontend checks: `npm run lint` and `npm run build` from `frontend` — passed.

## Measurement and identity findings

- `MeasurementsPage` had seven required inputs: chest, waist, hips, shoulder width, sleeve length, blouse length, and skirt length. This differs from the six-field Day 4 description.
- Values were held in React state only; the review screen did not call a measurement API. The design-saving API is a separate flow.
- `Measurement`, `MeasurementProfile`, and `User` model files were present as untracked files, but were not registered in `FitloomDbContext` or represented in its EF migration snapshot. They are not evidence of persisted measurement tables.
- No authentication or authorization middleware, identity claim handling, or `[Authorize]` policy was found. The anonymous design API does not establish a safe owner for private measurements.
- The configured `ConnectionStrings:FitloomDb` secret names the database `fitloom`. The Docker CLI is installed, but its PostgreSQL engine is not running. The reported `fitloom_dev` database was not configured or verified in this checkout; the live server identity/content for `fitloom` was not independently queried.
- No database connection, write, migration, or schema change was performed. The configured target name is `fitloom`; actual database availability and contents remain **unverified**.

## Scope boundary

The manual workflow can safely remain an explicitly session-only draft. Persistent measurement endpoints and frontend persistence are blocked until an identity/authentication design is approved and a non-destructive schema migration is reviewed and explicitly approved. Do not treat the existing design endpoint or unregistered model files as measurement persistence.
