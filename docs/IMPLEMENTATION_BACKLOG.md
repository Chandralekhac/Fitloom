# Fitloom Implementation Backlog

## 1. Safe foundations

### P0

- **Complete:** Add stable measurement-catalogue configuration for 20 categories and 28 measurement definitions.
- **Complete:** Add capture-session request/response contracts and persist consented four-view metadata.
- **Complete:** Add per-measurement source, capture-session, model-version, confidence, and verification fields.
- **Complete:** Persist additional configured manual measurements by stable key with unit-aware responses and catalogue-based range validation, while preserving the legacy request/response fields.
- **Complete:** Add additive migration with legacy source backfill and explicit unverified status; not yet applied to PostgreSQL.
- **Complete:** Add focused catalogue, capture-validation, provenance, migration, and abstention tests.
- **Complete:** Document no-model/no-ready states in the UI contract.

### P1

- Separate authenticated account data from anonymous prototype profiles.
- Add role-based authorization for measurement and study data.
- Add deletion and consent API operations.

## 2. Capture and guidance

### P0

- **Implemented (provisional):** Define a four-view request contract and capture metadata/quality labels.
- **Implemented (declaration only):** Record calibration method; no actual calibration or scale recovery is performed.
- **Implemented:** Add explicit incomplete, retake, uncalibrated, uncertain, and model-not-ready responses.
- **Incomplete:** Independently validate the capture protocol and false-ready thresholds.

### P1

- Evaluate the existing pose guidance on held-out participants.
- Replace heuristic view classification with a versioned on-device model when evidence supports it.
- Implement guided rotation video and calibrated multi-view capture when needed. The current contract explicitly rejects video as unsupported.

## 3. Measurement model

### P0

- Define independent reference protocol.
- Define per-measurement tolerances with tailoring review.
- Freeze held-out participant test set.
- Document MAE, RMSE, pass rate, abstention, and confidence calibration.

### P1

- Implement model artifact/inference integration (capture-session persistence and measurement provenance are in place).
- Implement body reconstruction only after calibration evidence is available.
- Implement circumference and linear-measurement extraction.
- Add human review and correction.

## 4. Garment and fit

### P0

- Create the configurable garment catalogue.
- Separate body, garment, and ease dimensions.
- Add qualified-tailor review status and rule provenance.
- Add garment-specific measurement requirements.

### P1

- Add preview realism evaluation.
- Add fit prediction using fabric and construction properties.
- Add physical-garment pilot and outcome tracking.

## 5. Privacy and operations

### P0

- Approve consent and retention policy.
- Configure production authentication.
- Add study-storage controls.
- Add deletion and access-review processes.

### P1

- Provision encrypted private storage.
- Add service authorization and audit logs.
- Add backup/restore tests.
- Add model and dataset artifact security controls.

## Acceptance gate

No backlog item may be described as complete until it:

1. Builds.
2. Has focused tests.
3. Preserves the existing UI unless integration requires a minimal contract change.
4. Documents its limitations and evidence level.
5. Has been reviewed for privacy and security impact.
