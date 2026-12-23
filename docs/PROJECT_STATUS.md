# Fitloom Project Status

**Audit date:** December 1, 2026
**Repository:** Chandralekhac/Fitloom
**Branch:** `main`
**Status label:** December measurement foundations implemented; model and accuracy validation remain incomplete

## Baseline

- The working tree was already dirty on `main`.
- Tracked modifications and untracked files include the existing frontend expansion, backend catalogue/measurement additions, migrations, documentation, test files, image assets, scripts, and ML utilities.
- No destructive Git or database operation was performed.
- The repository contains one commit in recent history: `afa262b Initial Fitloom project setup`.

## What exists

### Frontend

- React 19, TypeScript, and Vite application.
- Home, catalogue, garment detail, design, journal, measurement, camera-guide, camera-setup, bag, and standard-fit screens.
- MediaPipe Tasks Vision is present for provisional browser-side pose/framing guidance.
- Typed API services exist for designs and anonymous measurement profiles.
- Unit conversion and broad measurement-validation utilities exist.
- The camera flow does not capture or upload still images. It does not calculate body measurements.

### Backend

- ASP.NET Core Web API using .NET 10.
- EF Core and Npgsql/PostgreSQL configuration.
- Controllers and services for designs, catalogue products, and measurement profiles.
- `/health` endpoint.
- Swagger enabled in development.
- EF migrations cover the initial design schema, design alignment, catalogue, measurement profiles, and measurement consent.
- The measurement profile stores a per-profile access-token hash and consent version, plus extensible key/value measurements.

### Tests

- Backend xUnit and integration-test projects are present.
- Frontend Node tests cover unit conversion, measurement validation, navigation, pose framing, and view classification.
- The accuracy evaluator uses synthetic fixture data and does not constitute real-world evidence.
- The pose-dataset Python utility validates manifest structure and private dataset path rules.

### Documentation

- Product roadmap and architecture documents exist.
- A provisional measurement contract exists.
- Separate preview-realism and measurement-accuracy protocols exist.
- Pose-guidance and dataset-format documentation exists.
- Image-source metadata for existing public assets is tracked separately.

## Verification results

### Implemented and verified

- Backend tests/build: passed after the December foundations; 39 tests passed.
- Frontend tests: 15 passed.
- Frontend lint: passed.
- Frontend production build: passed.
- EF migration/snapshot model comparison passed; generated migration script contains the additive schema and legacy provenance backfill.
- `git diff --check` passed.

### Not verified

- PostgreSQL/schema state against a running database.
- A migration apply.
- Real camera-distance or body-view accuracy.
- Any real-world measurement accuracy.
- A real garment-fit pilot.
- Real preview realism.
- Production authentication or authorization.
- Production object storage and deletion workflow.
- Statistical confidence intervals for the 98% target.

## Database and migration status

- The EF context includes designs, catalogue products/images/variants, measurement profiles, and measurements.
- Migration history includes at least:
  - `20261016000000_InitialCreate`
  - `20261017100000_AlignDesignSchema`
  - `20261023000000_AddProductCatalog`
  - `20261102132032_AddMeasurementProfiles`
  - `20261102150915_AddMeasurementConsent`
- Docker Compose database startup is blocked because `POSTGRES_PASSWORD` is not configured in an ignored `.env` file.
- A new additive `AddCaptureSessionsAndMeasurementProvenance` migration adds capture sessions/views and per-measurement source, capture-session, model-version, confidence, and verification fields. Existing measurements are backfilled from their profile source and marked unverified.
- No migration was applied and no database reset or DDL operation was performed.
- Actual live PostgreSQL table state could not be confirmed without disclosing or changing local credentials.
- Any future migration requires a backup and schema-impact review.

## Measurement implementation status

The current implementation is a manual-profile or camera-assisted-manual workflow, not an automatic body scanner:

- Required manual keys: chest, waist, hips, shoulder, arm, blouse length, and skirt length.
- Optional capture context: height and weight.
- Each value is stored as a stable key, decimal value, unit, profile, and recording timestamp.
- Each measurement stores source, optional capture-session ID, optional model version, optional confidence, and verification status. Manual/camera-assisted saves are explicitly marked `unverified`; model version and confidence remain empty unless supplied by a trusted future workflow.
- Saving a profile can persist the four requested views, their client-reported framing/stability/quality metadata, calibration declaration, protocol version, and readiness result. This metadata is saved only with the existing explicit profile-storage consent.
- The profile ID and browser-held token provide anonymous prototype access.
- The backend requires a source and adult/consent declaration.
- The save endpoint preserves the existing seven typed fields and accepts additional configured `manual-supported` keys as stable-key/value pairs. Unknown, planned, duplicate, and out-of-range additional values are rejected. The response includes all stored keys and their units.
- Planned catalogue definitions remain metadata only until enabled with a supported manual-collection status and plausibility bounds; this does not enable camera measurement.
- Automatic camera measurements are not implemented.
- MediaPipe pose landmarks provide unvalidated front/left/back/right and framing heuristics only.

The key/value `Measurements` table is a suitable foundation for adding configurable catalogue keys. It should not be extended by adding garment-specific fixed columns.

## 360-degree measurement status

### Implemented and verified

- Capture-readiness API checks required front/left/back/right views, framing status, stability status, client-provided quality scores, and declared calibration method.
- Duplicate and unsupported view names are rejected; missing and low-quality views produce explicit incomplete/retake responses.
- Guided rotation-video mode has a typed contract and explicit unsupported/abstention response; video capture itself is not implemented.
- Capture sessions/views are persisted with profile saves, and measurements link to their associated session.
- Automatic measurement remains disabled, even when submitted metadata passes readiness checks.

### Not implemented or validated

- Independently validated multi-view capture-quality assessment.
- Camera calibration and scale recovery; the API records a calibration declaration and does not prove calibration.
- Segmentation and landmark stages.
- 3D/body-shape reconstruction stage.
- Cross-section/circumference extraction.
- Model inference and confidence-calibrated measurement output.
- Automated human-review/correction workflow.

### Implemented but not yet verified

- Live on-device landmark display and coarse framing guidance.
- Static, requested-view heuristics.
- Stability-oriented UX for the four-view flow.

### Not started

- Fitloom-owned pose or measurement weights.
- Capture completeness guarantees.
- Camera calibration.
- 3D reconstruction.
- Circumference estimation.
- Confidence-calibrated model outputs.
- Provenance fields for model/capture results.

## Garment and AI status

- Backend measurement and garment requirements are configuration-driven: 20 garment categories and 28 measurement definitions are exposed through `/api/measurement-catalogue`.
- The initial category set is broad but not an exhaustive enumeration of every regional garment; additional categories can be added through configuration.
- The existing profile save contract still covers only seven legacy measurements plus height/weight; catalogue metadata does not make every planned measurement collectable or validated.
- The catalogue model is flexible enough for configurable product categories and variants.
- Garment requirement statuses are provisional configuration, not tailor-approved production rules.
- No Fitloom-owned visualization or fit-prediction model exists.
- No hosted AI inference API is integrated.

## Privacy and dataset status

The app uses synthetic/example data and ordinary local browser camera frames for framing only. Existing safeguards include:

- No still-image capture or upload in the current camera flow.
- Browser-held random profile credentials.
- Token hashes rather than raw tokens in the database.
- Adult/consent declarations for measurement profile saving.
- Explicit documentation that the anonymous browser profile is not production authentication.

Pending safeguards include:

- Approved consent language and consent-version workflow.
- Authenticated identity and role-based authorization.
- Private encrypted study storage.
- Retention and deletion implementation.
- Dataset access control and participant linkage separation.
- Withdrawal/deletion propagation.
- Audit logs for sensitive-data access.

## Risks and blockers

1. Four photos alone cannot establish scale or reliable full-body circumferences.
2. The existing pose guidance is heuristic, not validated.
3. The 98% target is undefined until a measurement-specific tolerance and held-out study are agreed.
4. No local PostgreSQL credentials are configured for this session.
5. Existing image-source/licence metadata may block public release until confirmed.
6. The anonymous profile is suitable only as a prototype, not as production account security.
7. Tailoring rules must not be encoded as universal facts before qualified tailor validation.

## Prioritized next actions

1. Add a configurable garment/measurement-catalogue foundation to the domain.
2. Add capture-session and model-result provenance fields to future interfaces.
3. Select and document an initial capture protocol.
4. Approve a privacy and study protocol before collecting real images or measurements.
5. Create synthetic contract tests for API request/response shape only.
6. Configure a local PostgreSQL `.env` only if the user supplies/approves local credentials.
7. Migrate or seed the configured database only after backup and migration review.

## December 1 implementation foundations

### Implemented and verified

- A read-only, configuration-driven measurement catalogue API supports category and measurement additions without hardcoded garment logic.
- The API explicitly reports that every model component refuses automatic output while unvalidated.
- A capture-readiness API evaluates missing views, framing, stability, quality, calibration declaration, unsupported video mode, and model readiness.
- Capture session metadata is persisted only when the user explicitly saves a measurement profile; no image/video payload is transmitted or stored.
- Measurement provenance is persisted and returned, including model version, confidence, and verification status fields. Automatic model outputs are not implemented.
- The synthetic accuracy-evaluator script passes its checks; the example data correctly remains `NOT EVALUABLE`.
- Backend tests cover catalogue extensibility, migration compatibility/backfill SQL, capture validation/abstention, and provenance round-trip.
- Frontend tests, lint, and production build pass.
- The existing pose dataset Python tests were not run in this task.

### Not implemented or not verified

- Calibrated 360-degree capture and 3D reconstruction.
- Trained measurement estimation and confidence calibration.
- Held-out participant evaluation and a defensible 98% result.
- Applying the new migration to PostgreSQL; database credentials and a reviewed/available target database were not provided.

The evaluator's descriptive `PASS` must not be interpreted as a statistically supported 98% population claim. See [the measurement validation protocol](measurement-accuracy-validation.md) for a proposed confidence-interval gate and illustrative sample-size calculations.
