# Phase 2 Codebase Audit

**Audit date:** December 17, 2026
**Repository:** Chandralekhac/Fitloom
**Scope:** Existing FITLOOM repository and database configuration
**Audit rule:** No destructive Git command or database migration was performed.

## 1. Existing working functionality

### Frontend

- React 19, TypeScript, and Vite application.
- Existing screens include home, categories, garment detail, design composition, design journal, shopping bag, standard-fit, measurement entry, camera setup, camera guidance, and measurement preview.
- A browser-side MediaPipe pose landmarker is used for provisional frame guidance and requested-view classification.
- The live camera feed is processed on-device. The current flow does not capture still photos, upload frames, or store video.
- The frontend has typed unit conversion and measurement-validation utilities.
- The frontend can load, save, and delete an anonymous measurement profile through the backend.
- Automated frontend tests cover unit conversion, measurement bounds, navigation, direct camera-route consent, pose framing, and pose-view classification.

### Backend

- ASP.NET Core Web API targeting .NET 10.
- EF Core with Npgsql and a PostgreSQL `FitloomDb` connection.
- Existing controllers and services cover designs, product catalogue, measurement profiles, capture readiness, and measurement catalogue data.
- `/health` and Swagger in development are available.
- Measurement profiles use a browser-generated profile ID and SHA-256 access-token hash.
- Consent version and UTC acceptance time are persisted with measurement profiles.
- Individual measurements persist key, decimal value, unit, source, capture-session link, model version, confidence, verification status, and recording time.
- Capture sessions and per-view quality metadata have domain and database models.
- Capture-readiness evaluation explicitly rejects rotation-video mode and refuses automatic measurements until a validated model exists.
- The measurement catalogue and garment category requirements are configuration-driven.
- Automated backend tests cover 39 existing API, service, catalogue, migration, and data scenarios.

### Machine learning and validation utilities

- A MediaPipe pose-guidance integration exists in the frontend.
- A private pose-guidance dataset schema and Python dataset-validation utility exist.
- The accuracy-validation documentation and local evaluator distinguish preview realism, measurement accuracy, and garment fit.
- Synthetic fixtures exist; they are not real participant or physical-measurement evidence.

### Documentation

- The root roadmap, architecture, and README define the existing MVP and limitations.
- Measurement, privacy, validation, capture, dataset, product-catalogue, and project-status documents already exist.
- Existing documents consistently state that automatic measurement and 98% accuracy are not implemented or demonstrated.

## 2. Incomplete functionality

### Capture

- The four-view flow has browser pose heuristics but no validated capture-quality model.
- It does not capture or retain still images.
- Rotation-video capture has an explicit contract and abstention response, but recording and processing are not implemented.
- Capture metadata can be saved, but camera calibration is represented only as a declared method.
- The frontend does not expose a complete processing-state or result-correction workflow.

### Measurement

- The current user profile workflow is manual or camera-assisted-manual.
- Manual values are persisted with `unverified` status.
- Automatic model fields are stored but are not produced by a running measurement engine.
- Individual-measurement update/history APIs and correction-history records are not implemented.
- Unit conversion is implemented in frontend utilities, but backend canonical conversion and provenance-aware correction are incomplete.

### Reconstruction and computer vision

- Person detection and pose landmarks are available only through browser-side guidance.
- Segmentation, calibrated landmark extraction, multi-view alignment, scale estimation, 3D reconstruction, mesh export, and cross-section analysis are not implemented.
- There is no Fitloom-owned or validated body-measurement model.

### Product and user experience

- Garment-specific catalogue mappings exist as metadata, but many measurements remain unavailable or manual-supported rather than fully integrated into the end-to-end flow.
- The measurement preview does not display reconstructed views or a 3D representation.
- The UI clearly disclaims virtual try-on and automatic camera measurement.

### Security and privacy

- Access to anonymous profiles uses a browser-held token and profile ID rather than authenticated account ownership.
- Consent is a client declaration plus server-recorded version/timestamp.
- No verified adult/guardian consent, account authorization, audit trail, private-image storage, retention policy, or deletion propagation workflow is implemented.

## 3. Missing functionality

- Dedicated measurement calculation service using validated capture/reconstruction data.
- Segmentation and landmark extraction pipeline reusable outside the browser.
- Multi-view alignment and camera calibration.
- Scale estimation from a validated calibration target or trusted protocol.
- 3D body reconstruction, mesh generation, cross-sectional geometry, and view exports.
- Circumference and length extraction from reconstructed geometry.
- Low-confidence and unavailable measurement states with abstention reasons.
- Original-calculated-value preservation and correction history.
- Measurement update and history APIs.
- Accuracy-validation records for independently collected physical references.
- Per-measurement MAE, MAPE, median absolute percentage error, RMSE, tolerance performance, and held-out reporting.
- Privacy controls for real participant data: authentication, scoped authorization, audit logging, retention, withdrawal, and deletion.
- Processing-job status and failure handling for capture processing.

## 4. Existing architectural problems

- Anonymous profile access is not a production authentication boundary.
- The database model stores profile and measurement provenance, but lacks a correction/version entity.
- Capture-session metadata is linked to a profile and measurements, but processing status and reconstruction artifacts are absent.
- The browser pose-guidance code is not a measurement-calculation implementation and must not be promoted as one.
- Automatic and manual workflows share measurement rows, making provenance rules dependent on source fields rather than explicit result/version domain objects.
- There is no separate processing pipeline or queue boundary for video/image inference.
- The frontend currently maintains much of the capture workflow in page and app state rather than a dedicated session state machine.
- Accuracy evidence is not connected to real database records or a participant-validation store.

## 5. Database compatibility issues

### Migration history

EF migration history found in the project:

- `20261016000000_InitialCreate`
- `20261017100000_AlignDesignSchema`
- `20261023000000_AddProductCatalog`
- `20261102132032_AddMeasurementProfiles`
- `20261102150915_AddMeasurementConsent`
- `20261201094617_AddCaptureSessionsAndMeasurementProvenance`

The latest migration is additive and includes:

- Capture sessions and capture-session views.
- Capture-session foreign keys and provenance on measurements.
- Measurement source, model version, confidence, and verification-status fields.
- Constraints for positive values and confidence/quality ranges.
- Backfill of existing measurement source and `unverified` verification status.

### Live database state

- The existing local User Secrets entry contains `Database=fitloom` but a placeholder password.
- Attempting to run EF migration inspection against `localhost:5432` returned PostgreSQL password authentication failure.
- Docker Desktop's Linux engine is unavailable, and `.env` does not exist or does not provide `POSTGRES_PASSWORD`.
- Docker Compose therefore cannot start the database in the current environment.
- Live table contents, migration-history records, indexes, foreign keys, and pending migrations could not be verified against PostgreSQL.
- No database migration was applied.

No migration should be applied until the real credential is provided by the owner and the live schema, `__EFMigrationsHistory`, row counts, and migration snapshot are reviewed and backed up.

## 6. Required implementation changes

1. Reconcile the live `fitloom` schema and migration history before any DDL.
2. Add backend capture-session and processing APIs that remain explicit about unsupported model output.
3. Add measurement calculation abstractions, result records, correction history, history retrieval, and unit conversion.
4. Add reusable Python modules for validation, pose extraction, segmentation, calibration, reconstruction, and measurement extraction.
5. Integrate only validated processing stages; preserve explicit unavailable/low-confidence states.
6. Extend the frontend around capture review, processing status, result provenance, manual corrections, and saved-profile retrieval.
7. Implement real accuracy-validation data structures and imports while preserving pseudonymous identifiers and participant privacy.
8. Replace prototype anonymous access with a deliberate authentication/authorization design before production use.
9. Implement private storage and deletion only with approved configuration and consent; do not activate cloud upload as part of existing MVP behavior.
10. Update the audit, implementation-status, and technical specifications whenever a milestone changes actual status.

## 7. Dependencies required

### Already available

- .NET 10 SDK.
- Node.js 20.19+ or 22.12+ compatible runtime.
- React, Vite, TypeScript, EF Core, Npgsql, xUnit, and MediaPipe Tasks Vision packages.
- Local PostgreSQL 17 binaries.

### Missing or not configured

- A real local PostgreSQL connection/password for the existing `fitloom` database.
- Docker Desktop engine or a separately running PostgreSQL 16/17-compatible instance.
- Python executable/launcher for the existing Python validation utilities.
- A Fitloom-owned, licensed, and validated pose/segmentation/measurement model where production inference is required.
- Calibrated capture hardware or an independently defined calibration protocol.
- Consented real participant reference measurements and reconstruction validation data.
- Private object storage and configured retention/deletion services, if storage is later approved.
- Authenticated account and authorization infrastructure.

## 8. Milestone 1 verification results

| Check | Result |
|---|---|
| Backend build | Passed |
| Backend tests | Passed: 39 |
| Frontend tests | Passed: 15 |
| Frontend build | Passed |
| Python tests | Not run: Python executable unavailable in the current session |
| PostgreSQL live schema inspection | Blocked: placeholder credential returned authentication failure |
| EF migration application | Not performed |
| Docker database startup | Blocked: Docker engine unavailable and `POSTGRES_PASSWORD` not configured |
| Destructive Git/database operation | Not performed |

## 9. Milestone 1 conclusion

Phase 2 has substantial MVP foundations: catalogue configuration, manual measurement profiles, consent declarations, four-view capture metadata, capture readiness, privacy disclaimers, and browser-side pose guidance. It does not yet contain an implemented, validated 360-degree measurement engine or 3D reconstruction pipeline.

The existing database cannot be reconciled until valid credentials and a reachable database are available. The next implementation milestone is database reconciliation and backend work, starting only with a backup and migration-history review.
