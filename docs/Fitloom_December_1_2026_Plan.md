# Fitloom --- December 1, 2026

## Working Session Plan: 360° Body Measurement + All Traditional Clothing

**Project:** Fitloom\
**Session objective:** Re-establish the existing project, lock the
expanded product and AI architecture, and begin the first safe
implementation foundations.\
**Important scope decision:** UI redesign is intentionally deferred.
Preserve the current UI and focus on backend, database, model
architecture, data contracts, measurement science, and test foundations.

------------------------------------------------------------------------

# 1. Product decisions --- authoritative for this session

## 1.1 Fitloom is not limited to lehengas and blouses

Lehengas and blouses were initial validation examples, not product
boundaries.

Fitloom must be designed as a broad clothing and custom-fitting platform
supporting:

### Traditional Indian clothing

-   Sarees and blouse designs
-   Lehengas, cholis and skirt sets
-   Anarkalis
-   Salwar kameez
-   Churidar suits
-   Straight-cut, A-line and other suit styles
-   Sharara and gharara sets
-   Kurtis, kurtas and kurta sets
-   Traditional gowns and ethnic dresses
-   Regional and other traditional garment styles

### Additional categories

-   Indo-western clothing
-   Dresses, including Western-style dresses where useful for
    measurement and fit validation
-   Future categories through configurable garment definitions

Do not hard-code the platform around a single garment category. Use a
flexible garment taxonomy, garment-specific measurement requirements,
and configurable fit/ease rules.

## 1.2 360° body measurement is a core product objective

The long-term objective is to estimate a person's body dimensions around
the full body and produce a consistent 3D body representation where
technically supported.

This is not simply a front-photo measurement feature.

Design for a capture workflow that can use: - Front view - Left-side
view - Back view - Right-side view - A guided full-rotation video or
additional views where useful and technically validated

The implementation must assess whether the capture is complete,
sufficiently calibrated, and suitable for measurement. Do not infer
unseen body geometry from insufficient input and present it as verified.

A single ordinary RGB image cannot reliably provide all body
circumferences. Accurate scale recovery and circumference estimation
require an appropriate capture protocol, calibration/scale information,
suitable views, and validation against independently measured ground
truth.

The initial implementation should establish the architecture and data
contracts for multi-view/3D measurement. Do not claim that a
production-quality 360° scanner or 98% accuracy has been achieved merely
because a pipeline or API exists.

## 1.3 AI ownership direction

Fitloom intends to develop and own its core AI capabilities: 1. Body
reconstruction and measurement estimation. 2. Garment visualization /
virtual try-on. 3. Garment fit prediction and recommendations.

Do not silently replace these capabilities with third-party hosted AI
inference APIs.

Approved frameworks, libraries, mathematical methods and training
infrastructure may be used. Any pretrained model or external model
weights must be clearly identified, justified, licensed appropriately,
and approved before adoption. Keep a record of model provenance and
dependencies.

For this session, assume the selected direction is: - Fitloom-owned
model development. - No third-party hosted AI inference APIs for core AI
features. - Open-source frameworks/libraries may be evaluated. - Do not
assume that every neural network must be implemented from low-level
primitives.

## 1.4 Dataset and privacy direction

The preferred direction is private, encrypted storage with explicit
participant consent, access controls, retention rules and a deletion
workflow.

However, do not upload real participant images or measurements to
cloud/shared storage until the storage configuration, consent language,
retention duration, access policy and deletion process are explicitly
approved and implemented.

Use synthetic, generated, or otherwise lawfully available test data for
initial engineering. Do not invent real participant records.

## 1.5 UI direction

The user will work on UI later because the current UI does not yet match
the desired experience.

For this session: - Preserve the existing frontend and Figma-related
work. - Do not redesign pages, change branding, or replace layouts. - Do
not spend the session polishing CSS or adding decorative screens. - Only
make a minimal UI/API contract change if essential for integration, and
document it first. - Prioritize architecture, model foundations,
database/API contracts, testability and documentation.

------------------------------------------------------------------------

# 2. Existing project --- preserve and inspect first

Expected local project:

`C:\Users\Chandralekha\Fitloom`

Existing folders: - `frontend` - `backend` - `docs`

Known technology: - Frontend: React + TypeScript + Vite - Backend:
ASP.NET Core Web API - Database: PostgreSQL - ORM: EF Core + Npgsql -
AI/model development: Python-based training and evaluation pipeline -
Integration: internal model inference interface called by the ASP.NET
backend

Previously existing backend project:
`backend\Fitloom.Api\Fitloom.Api.csproj`

Previously existing database names included `fitloom_dev` and `fitloom`.
Confirm which database is configured and used. Do not delete, rename,
recreate or reset either database.

Previously discussed schema includes designs, design images/revisions,
measurement profiles, measurements/history, products/variants,
boutiques, carts, orders and related entities. This is historical
context, not proof of the current database state. Inspect the actual
schema and migrations before making decisions.

## Mandatory safety rules

Before modifying files: 1. Inspect Git branch, working tree and recent
commits. 2. Identify user changes and uncommitted files. 3. Do not
discard, reset, clean, stash, overwrite or revert user work. 4. Read
existing source files and migrations. 5. Back up or otherwise protect
data before any schema operation. 6. Never run destructive SQL or
database reset commands. 7. Do not generate duplicate entities,
migrations, endpoints or services. 8. Do not report a feature as
complete unless it builds and has been tested. 9. Ask before any
destructive, irreversible, paid, cloud-upload or externally visible
operation.

------------------------------------------------------------------------

# 3. Today's outcomes

By the end of this working session, aim to produce:

1.  A verified project audit.
2.  An updated `docs/PROJECT_STATUS.md`.
3.  An agreed 360° measurement architecture.
4.  A garment taxonomy and measurement-requirement design.
5.  A model/data pipeline architecture and documented interfaces.
6.  A measurement accuracy and validation specification.
7.  A privacy and dataset design, without real-image uploads.
8.  A prioritized implementation backlog.
9.  If the audit permits, a small, non-destructive first engineering
    foundation with tests.

Do not force all nine outcomes if the repository has blockers. Report
blockers honestly.

------------------------------------------------------------------------

# 4. Work sequence

## Stage 0 --- Establish a safe baseline

Inspect: - Git status and current branch - Repository structure -
Existing documentation - Frontend package and build scripts - Backend
project and build/test projects - Configuration and environment variable
names (never print secrets) - Existing migrations - Actual PostgreSQL
database/schema/table state - Existing API routes - Existing measurement
and design workflows

Run safe build/test commands where practical.

Do not expose passwords, connection strings, tokens, private participant
data or secrets in the report.

**Deliverable:** `docs/PROJECT_STATUS.md`

Include: - What exists - What builds - What tests pass/fail - What is
partially implemented - What is missing - Database/migration status -
Risks and blockers - Exact next actions

## Stage 1 --- Define the 360° measurement system

Design the pipeline as separate stages:

1.  Capture guidance and capture-session metadata.
2.  Input validation and image/video quality assessment.
3.  Camera/calibration and scale recovery strategy.
4.  Multi-view alignment and body segmentation.
5.  Body landmark/keypoint detection.
6.  Multi-view or 3D body representation/reconstruction.
7.  Cross-section extraction and circumference estimation.
8.  Linear measurement extraction.
9.  Confidence and uncertainty estimation.
10. Quality checks and out-of-range detection.
11. Human review/manual correction.
12. Persist approved measurements with model and capture provenance.

### Capture requirements to investigate

-   Consistent camera distance and height.
-   Full body visible, including head and feet where required.
-   Neutral posture and consistent arm positioning.
-   Adequate lighting and plain background guidance.
-   Camera orientation and lens-distortion considerations.
-   Scale/calibration method.
-   Clothing that does not obscure body contours, while preserving
    privacy and dignity.
-   Hair, loose garments, accessories and occlusion handling.
-   Capture completeness and repeat-capture instructions.
-   Whether a guided rotation video, four discrete views, or both is
    most feasible for the MVP.

Do not assume that four photos automatically produce an accurate 3D
body. Compare viable approaches and document their limitations.

### Measurement catalogue --- initial target

Create a configurable measurement catalogue. At minimum, assess:

**Torso and upper body** - Bust/chest circumference - Underbust
circumference - Waist circumference - Upper hip and full hip
circumference - Shoulder width - Neck circumference - Across-front and
across-back width where required - Armhole circumference - Upper-arm
circumference - Elbow circumference - Wrist circumference - Sleeve
length - Front and back torso lengths

**Lower body** - Waist-to-floor / skirt length where applicable -
Inseam - Outseam - Thigh circumference - Knee circumference - Calf
circumference - Ankle circumference - Rise/crotch-related measurements
where validated

**Additional configurable measurements** - Garment-specific lengths,
widths, circumferences and construction measurements. - Regional
tailoring measurements as the catalogue expands.

For every measurement define: - Unique stable key - Display name -
Anatomical/garment landmarks - Measurement path or plane - Unit (store
consistently; support conversion) - Required capture views - Whether it
is circumference, linear distance, angle or derived value - Confidence
and validation rules - Garment categories that require it - Manual
measurement instructions - Known limitations

Do not assume every listed measurement can be reliably inferred from the
same views. Record required evidence per measurement.

## Stage 2 --- Design a garment taxonomy for all categories

Use a hierarchy/configuration rather than scattered `if` statements.

Suggested top-level categories: - Saree - Blouse - Lehenga / choli /
skirt set - Anarkali - Salwar kameez - Churidar - Straight suit - A-line
suit - Sharara - Gharara - Kurti / kurta / kurta set - Ethnic gown -
Ethnic dress - Indo-western - Other traditional / regional - General
dress category for additional validation and future expansion

The design should allow adding a new category without changing the core
measurement engine.

For each garment type, define: - Category and subcategory - Required
body measurements - Optional measurements - Garment-specific
dimensions - Ease allowance / intended fit - Length and silhouette
attributes - Fabric and drape attributes where relevant -
Design/customization attributes - Validation rules - Preview
requirements - Tailoring notes

Important distinctions: - Body measurements describe the person. -
Garment measurements describe the finished garment. - Ease describes the
intended difference between body and garment dimensions. - Preview
realism is not proof of physical fit.

Do not encode unverified tailoring rules as universal facts. Make rules
configurable and validate them with qualified tailoring input.

## Stage 3 --- AI/model architecture

Keep training, evaluation and inference separate.

Proposed logical components:

### A. Measurement model

-   Capture quality assessment
-   Body segmentation / landmarks
-   Multi-view correspondence
-   3D reconstruction or body-shape representation
-   Measurement extraction
-   Confidence and quality estimation

### B. Garment visualization model

-   Garment image/description understanding
-   Garment structure and attribute representation
-   Person/body representation input
-   Garment-to-person visualization
-   Design revision and preview evaluation

### C. Fit prediction model

-   Body measurements and shape
-   Garment dimensions
-   Fabric properties and stretch where known
-   Ease and fit preferences
-   Fit outcome prediction by body region
-   Recommendations and uncertainty

The three components must have explicit versioned interfaces. Avoid
coupling all logic into one model or one API endpoint.

### Model service integration

Evaluate a Python model service behind a documented internal interface.
ASP.NET remains the system-of-record backend for users, permissions,
designs, measurements and persistence.

Define: - Request/response schemas - Model version - Input validation -
Timeouts and error handling - Logging without sensitive image payloads -
Authentication/service authorization - Resource limits -
Health/readiness checks - Reproducible environment and dependency
versions

Do not introduce Kubernetes or unnecessary microservices for the MVP.

## Stage 4 --- Dataset and privacy design

Design dataset metadata and workflows before collecting real images.

A sample may need: - Random participant/sample identifier - Explicit
consent record and consent version - Capture session identifier -
Capture view and capture metadata - Verified reference measurements -
Units and measurement protocol - Annotation/version metadata - Quality
review status - Dataset split - Model/data provenance - Retention and
deletion status

Privacy requirements: - Minimize collected data. - Separate
identity/contact data from image/measurement samples. - Restrict access
by role. - Encrypt data in transit and at rest. - Define retention and
deletion rules. - Support consent withdrawal and deletion propagation. -
Do not use participant data for unrelated purposes. - Do not upload real
images until policy and implementation are approved.

Do not place secrets in source control. Do not create a cloud bucket or
upload workflow as part of today's work without explicit approval.

## Stage 5 --- Accuracy and validation specification

The user's long-term goal is at least 98% measurement accuracy. Treat
this as a research and validation target, not an existing capability or
guaranteed outcome.

Define a measurement-by-measurement evaluation protocol.

At minimum report: - Mean absolute error (MAE) - Root mean squared error
(RMSE) - Mean/median absolute percentage error where mathematically
appropriate - Percentage of predictions within a pre-agreed tolerance -
Failure/abstention rate - Confidence calibration where feasible -
Results by measurement type and capture condition - Results across
representative body shapes and sizes

Use independent reference measurements collected with a documented
protocol. Avoid data leakage: samples from the same participant must not
be spread across training and test splits in a way that inflates
performance.

Define tolerances with tailoring/domain input. Do not use one universal
tolerance for every measurement.

A 98% claim must specify exactly what it means, for example: the
percentage of tested measurements falling within a defined
measurement-specific tolerance on a held-out participant test set. Do
not call a model "98% accurate" based only on average percentage
similarity or training performance.

The system must be allowed to say: - Capture insufficient - Measurement
uncertain - Please retake - Manual measurement required

A safe abstention is better than a fabricated measurement.

## Stage 6 --- Existing application integration

Only after the audit and interface design: - Identify how the existing
measurement profile entities can represent new measurements. - Prefer
extensible measurement keys/catalogue over a fixed set of six columns,
if consistent with the existing schema. - Preserve measurement history
and provenance. - Determine how a capture session relates to a
measurement profile. - Determine how a garment category selects its
required measurements. - Define ASP.NET-to-model-service contracts. -
Keep current UI working; no redesign in this session.

Any database change must be justified against the actual existing schema
and implemented through a reviewed migration. Do not run a migration
until its impact is understood and data is protected.

------------------------------------------------------------------------

# 5. Suggested repository organization

This is a target to compare with the existing repository, not an
instruction to blindly create duplicate folders.

Possible structure:

``` text
Fitloom/
  frontend/
  backend/
    Fitloom.Api/
    [existing backend projects]
  ai/
    measurement/
      capture/
      preprocessing/
      landmarks/
      reconstruction/
      measurements/
      evaluation/
      tests/
    visualization/
    fit_prediction/
    shared/
  docs/
    PROJECT_STATUS.md
    architecture.md
    plan.md
    AI_ARCHITECTURE.md
    MEASUREMENT_SPECIFICATION.md
    GARMENT_TAXONOMY.md
    DATASET_AND_PRIVACY.md
    MODEL_EVALUATION.md
```

Only create folders that have an agreed purpose. Follow the repository's
existing conventions where sensible.

------------------------------------------------------------------------

# 6. Today's implementation boundaries

## Do today

-   Audit and document the repository.
-   Define the 360° capture and measurement architecture.
-   Define measurement catalogue and metadata.
-   Define all-category garment taxonomy.
-   Define model service contracts.
-   Define evaluation metrics and test protocol.
-   Define privacy-safe dataset metadata.
-   Add small, isolated, testable foundations if the audit confirms they
    fit the current architecture.
-   Build and test all changed code.

## Do not do today

-   Redesign the UI.
-   Replace the frontend.
-   Rewrite the ASP.NET backend.
-   Recreate or reset PostgreSQL.
-   Delete or rewrite existing migrations.
-   Claim a complete 3D scanner.
-   Claim 98% accuracy without held-out test evidence.
-   Upload real participant images.
-   Integrate a third-party hosted AI inference API.
-   Generate fake model outputs and present them as real inference.
-   Build all clothing visualization and fit prediction models in one
    rushed step.

------------------------------------------------------------------------

# 7. Required end-of-session report

At the end, update `docs/PROJECT_STATUS.md` and report:

1.  Current Git branch and whether the working tree was already dirty.
2.  Files inspected.
3.  Files created or changed.
4.  Frontend build result (if run).
5.  Backend build result (if run).
6.  Test results.
7.  Database/schema findings and whether any migration was applied.
8.  360° measurement design decisions and unresolved research questions.
9.  Garment taxonomy and how new categories will be added.
10. AI components implemented versus only designed.
11. Dataset/privacy safeguards in place versus pending.
12. Accuracy metrics defined and whether any real evaluation has
    occurred.
13. Blockers and risks.
14. Exact next implementation tasks.

Clearly label every item as one of: - Implemented and verified -
Implemented but not yet verified - Designed/documented only - Not
started - Blocked

Do not mark the session complete if builds/tests fail without
documenting the failure.

------------------------------------------------------------------------

# 8. Definition of success for December 1

The session is successful when Fitloom has a verified understanding of
its current state and a technically coherent path toward:

-   360° multi-view/3D body measurement.
-   A configurable measurement catalogue.
-   All traditional Indian clothing categories, plus extensible dress
    categories.
-   Fitloom-owned measurement, visualization and fit-prediction models.
-   Independent preview-realism and physical-fit validation.
-   A defensible, measurable route toward the 98% measurement target.
-   Privacy-safe dataset development.
-   Preservation of the existing application and database.
-   UI redesign deferred until the user is ready.

**Start with Stage 0. Audit first. Do not begin broad code generation
until the audit and architecture gaps are understood.**
