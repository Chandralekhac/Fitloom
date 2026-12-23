# Fitloom — Day 5 Implementation Plan

**Focus:** Complete the existing frontend + backend measurement workflow, connect it to existing persistence safely, and add a repeatable accuracy evaluation framework.

**First category:** Women's ethnic wear (blouses, lehengas, and similar garments).

## Important: what “98% accuracy” means

Treat 98% as a validation target, not a result we can promise from code alone. For each supported measurement, calculate:

`APE (%) = abs(predicted_cm - reference_cm) / reference_cm * 100`

A case passes when APE is at most 2%. Report the pass rate separately for every measurement. Do not claim success until the method has been compared against trusted reference measurements from real participants measured consistently by a trained tailor or qualified measurer. Synthetic test values prove that the evaluator works; they do not prove real-world accuracy. If a validated camera-scanning model and reference dataset do not exist yet, mark camera accuracy **NOT VALIDATED** and finish the reliable manual workflow and evaluation framework first.

## Day 4 baseline to verify

The prior session reported that Day 4 database checks were completed, existing design-saving behaviour was preserved, and the measurement API was paused pending product validation. The existing `MeasurementsPage` reportedly has six fields: chest, waist, hips, shoulder, arm, and leg. Values were reportedly kept in browser-session-only storage rather than persisted user records. PostgreSQL databases `fitloom_dev` and `fitloom` both exist, and `fitloom.users` reportedly had zero rows at the time. Verify these facts in the current checkout; do not assume they remain unchanged.

## Safety rules — do not skip

1. Preserve the current code, uncommitted work, design-saving behaviour, and database contents.
2. Do not drop/truncate tables, reset/recreate databases, or run destructive commands.
3. Do not apply schema-changing migrations without explaining the need and getting explicit approval.
4. Do not guess connection strings, routes, framework commands, table names, or authentication behaviour. Inspect the repository first.
5. Reuse existing architecture and conventions. Do not create duplicate files if an equivalent already exists.
6. Do not log raw body measurements, images, tokens, passwords, or connection secrets.
7. Never show a “saved” state until the backend confirms persistence.
8. If user identity/authentication is missing, do not invent insecure ownership rules; document the blocker and protect development endpoints appropriately.

## Phase 0 — Safe repository baseline

- Inspect current Git branch/status; preserve uncommitted changes.
- Locate the frontend, backend, configuration, migrations, database context, measurement page, measurement-related API/model/service, design-save flow, and tests.
- Determine existing framework/tool versions and actual build/test commands from project files.
- Check the current local database target without printing credentials. Do not write to a database until its identity is clear.
- Run baseline builds/tests where safe and record existing failures before editing.
- Create `docs/day-5-baseline.md` if the repository's documentation structure supports it.

## Phase 1 — Measurement contract

Create or update `docs/measurement-contract.md` using the existing naming conventions. For each supported field, document its meaning, anatomical landmarks, unit, plausible validation range, required/optional status, and source (`manual`, `camera_estimate`, or `tailor_verified`). Clarify exactly what “chest/bust”, “shoulder”, “arm”, and “leg” mean; ambiguous landmarks undermine accuracy. Do not silently rename persisted fields.

- Store/calculations: canonical centimetres.
- Support cm/in if consistent with the existing UI; conversion: 1 inch = 2.54 cm.
- Convert at the boundary once; avoid repeated rounding. Round for display only.
- Explain how a user/tailor takes each measurement consistently.
- Document consent and privacy requirements before any future camera capture.
- Keep preview realism, body-measurement accuracy, and garment fit as separate validation tracks.

## Phase 2 — Frontend implementation

Inspect the existing framework and update its current files/patterns rather than rebuilding the app.

1. Complete the existing measurement form for the currently supported fields.
2. Add clear instructions/landmarks, unit handling, accessible labels, keyboard navigation, loading/error/success states, and field-level validation.
3. Reject non-numeric, non-finite, zero/negative, and clearly implausible values. Do not silently change user input.
4. Add/update the typed API service and request/response types according to existing conventions. Use existing environment configuration rather than hard-coded URLs.
5. Wire the UI to the real backend. Treat browser storage as a draft only if appropriate; do not present session-only values as persisted records.
6. Display backend-confirmed values and status/source. If camera scanning is not implemented and validated, do not fake a scan or label mock estimates as accurate.
7. Keep garment-specific tailoring requirements distinct: six body measurements do not automatically provide every measurement needed to make a blouse or lehenga.
8. Add/update frontend tests for unit conversion, validation, API success/failure, and no false “saved” state. Use the existing test framework.

## Phase 3 — Backend implementation

Inspect the current backend structure and complete only missing parts using its existing architecture.

1. Add/update typed request and response DTOs, field-level validation, canonical units, and stable record identifiers where supported.
2. Add/update create/update/read endpoint(s) only as required by the current workflow and existing routing conventions.
3. Implement service/business validation and persistence through the existing data layer/ORM.
4. If authentication exists, enforce that users can only access their own records. If identity is not reliable yet, document the blocker rather than inventing insecure ownership.
5. Handle missing records, invalid payloads, duplicate/conflicting updates, and database failures consistently with existing error conventions.
6. Reuse existing tables, constraints, and migrations. If a schema change appears necessary, generate/review a non-destructive migration and stop for explicit approval before applying it to either database.
7. Never log raw measurements or secrets.
8. Add/update backend tests for valid and invalid payloads, unit conversion, missing records, ownership/access controls where applicable, and persistence using the existing test setup. Use an isolated test database/fixture, never destructive tests against `fitloom` or `fitloom_dev`.

## Phase 4 — Accuracy evaluation framework

Create `docs/measurement-accuracy-validation.md` and a small script/test utility using the existing language/toolchain. Avoid unnecessary dependencies.

The evaluator should accept anonymised case IDs plus reference and measured values, and report for every measurement:

- sample count and invalid/missing pairs
- mean absolute error in centimetres
- median absolute error in centimetres
- 95th percentile absolute error where sample size supports it
- percentage of cases with APE ≤ 2%
- pass/fail against the agreed 98% target
- a warning when the sample is too small to support a meaningful claim

Include synthetic fixtures labelled **SYNTHETIC — NOT EVIDENCE OF REAL-WORLD ACCURACY**. Document a consent-based validation protocol using consistent measurement landmarks and trained reference measurers; track repeated measurements and disagreement between measurers. Keep camera measurement, preview realism, and actual garment-fit scores separate. Do not commit identifiable participant data or real measurements to Git.

## Phase 5 — End-to-end verification

Discover and run the actual commands from the repository. Verify and record:

- [ ] Frontend build passes.
- [ ] Backend build passes.
- [ ] Relevant frontend tests pass.
- [ ] Relevant backend tests pass.
- [ ] Existing design-saving workflow still works.
- [ ] Valid measurements can be entered and submitted through the UI.
- [ ] Backend rejects invalid values with clear field errors.
- [ ] Successful values can be read back from backend persistence.
- [ ] Refreshing the page does not falsely imply session-only data was saved.
- [ ] Unit conversion works both ways without conversion drift.
- [ ] Errors do not leak secrets or raw personal measurements.
- [ ] No destructive DB commands or unapproved migrations were run.
- [ ] Accuracy, preview realism, and garment fit are reported separately.

Fix failures and rerun affected checks. Generated code is not considered complete until builds, tests, and manual checks have been executed.

## Files to inspect/create (logical responsibilities, not guaranteed paths)

Documentation:
- `docs/day-5-baseline.md`
- `docs/measurement-contract.md`
- `docs/measurement-accuracy-validation.md`

Frontend: existing measurement page/form, API service/types, validation/conversion helper if needed, and related tests.

Backend: existing request/response DTOs, controller/endpoint, service, persistence mapping only if needed, and related tests.

Accuracy: evaluation utility and synthetic fixtures, using the current toolchain.

**Do not create duplicates.** Find equivalent existing files first and update those.

## VS Code coding-agent execution prompt

> Read `docs/day-5-plan.md` fully and execute Day 5 in phases, starting with Phase 0. Inspect the actual repository before editing. Preserve all existing code, uncommitted changes, design-saving behaviour, configuration, and both PostgreSQL databases (`fitloom_dev` and `fitloom`). Do not delete/recreate tables, reset databases, run destructive commands, or apply migrations without my explicit approval. Do not invent file paths, commands, schema fields, APIs, or authentication. Reuse the existing architecture and write/update all frontend and backend files genuinely needed for the measurement workflow. Add tests and the measurement-accuracy evaluation framework. The 98% target means at least 98% of validated cases per measurement have absolute percentage error ≤ 2%; do not claim it is achieved without real reference data. Keep preview realism, measurement accuracy, and actual garment fit separate. After each phase, report files changed, commands run, results, and blockers. Stop and ask before any destructive or schema-changing action. Finish with a truthful pass/fail checklist and exact manual verification steps.

## Day 5 completion criteria

- [ ] Existing code and databases remain intact.
- [ ] Measurement definitions and accuracy metric are documented.
- [ ] Frontend form is validated and wired to actual backend persistence, or a concrete blocker is documented.
- [ ] Backend endpoint/service/persistence safely follow existing architecture, or a concrete blocker is documented.
- [ ] Automated tests cover core validation and unit conversion.
- [ ] Accuracy evaluation utility and protocol exist.
- [ ] Build/test results are recorded.
- [ ] Existing design-saving flow still works.
- [ ] Camera accuracy is explicitly marked **NOT VALIDATED** unless real validation evidence exists.
- [ ] No unsupported 98% accuracy claim is made.

## Required end-of-session report

1. Files created/modified.
2. Frontend build and test results.
3. Backend build and test results.
4. Database target used and confirmation no destructive schema changes occurred.
5. Exact end-to-end manual test steps.
6. Accuracy evidence, sample count, and per-measurement results—or explicit statement that no real-world accuracy result is available yet.
7. Remaining blockers for camera scanning, preview realism, and real garment-fit validation.
