# Fitloom AI and Model Architecture

## Ownership and integration direction

Fitloom owns the core measurement, visualization, and fit-prediction capabilities. Hosted inference APIs and third-party model providers are not baseline dependencies for these core features.

Open-source frameworks, libraries, and approved pretrained weights may be evaluated. Adoption requires:

- License review.
- Provenance documentation.
- Dependency and security review.
- Resource/latency assessment.
- Explicit prohibition or approval of data used by the provider.
- A Fitloom-owned interface independent of the provider.

## Logical components

### Current implementation status

- The four-view readiness API and its validation/abstention states are implemented.
- Capture sessions and view metadata can be persisted with an explicitly consented measurement-profile save.
- Measurement records carry source, capture-session ID, model version, confidence, and verification status.
- Current saved manual or camera-assisted measurements are unverified and do not claim a model version or confidence.
- There is no automatic measurement model, calibrated scale recovery, 3D reconstruction, or guided rotation-video capture. Client-reported capture scores are not independently validated.

### 1. Capture quality and guidance

Responsibilities:

- Validate requested view and person presence.
- Assess full-body framing and neutral stance.
- Detect inadequate light, blur, occlusion, and unsupported clothing conditions.
- Verify a stable hold interval.
- Produce front/left/back/right completeness metadata.
- Abstain when the view is uncertain.

This component is separate from body measurement. The current browser MediaPipe integration is only a heuristic preview.

### 2. Segmentation and landmarks

Responsibilities:

- Segment person/body contours.
- Detect 2D landmarks.
- Associate corresponding landmarks across views.
- Estimate visibility and keypoint uncertainty.
- Preserve no raw imagery in logs or API responses.

### 3. Calibration and scale

No ordinary RGB frame should be presented as calibrated solely from height or weight. Supported scale strategies must be compared:

- User-supplied measurement/landmark scale.
- Fiducial or known-size reference.
- Calibrated camera intrinsics.
- Consistent multi-view geometry.
- Device depth sensors where available.

Uncalibrated four-view phone capture is not automatically a 360-degree measurement system.

### 4. 3D/body reconstruction

The reconstruction stage should output a versioned body representation with:

- Model and weights version.
- Landmark confidence.
- View coverage.
- Calibration evidence.
- Occluded or uncertain regions.
- Reconstruction uncertainty.

A 3D visualization or mesh is not, by itself, proof of accurate circumferences.

### 5. Measurement extraction

Extract configurable linear measurements and cross-sectional circumferences using stable measurement keys. Preserve:

- Raw estimate.
- Canonical unit.
- Source type.
- Capture-session ID.
- Model version.
- Confidence.
- Quality/uncertainty status.
- Human-reviewed/corrected value and reviewer status.

### 6. Human review

The system must support:

- Capture insufficient.
- Measurement uncertain.
- Retake capture.
- Manual measurement required.
- Review and correction by the user or trained tailor.

No output is silently represented as tailor verified.

## ASP.NET integration

ASP.NET remains the system of record for:

- Users or anonymous prototype profiles.
- Consent records.
- Designs and garment configuration.
- Measurement profiles and history.
- Capture sessions.
- Model-result approvals.

An internal model interface may be a Python service, but it must not become the first implementation obligation for the MVP. Any service contract includes:

- Versioned request/response schemas.
- Authentication or service authorization.
- Input and output limits.
- Timeout and retry policy.
- Health/readiness endpoints.
- Resource limits.
- Structured operational logs without image payloads or personal values.
- Reproducible dependency versions.
- Model/artifact provenance.

## Visualization

Garment visualization has separate:

- Garment/description understanding.
- Garment structure and attributes.
- Person/body representation.
- Garment-to-person rendering.
- Revision and preview evaluation.

Previews are illustrative only until preview-realism and physical-garment studies establish separate evidence.

## Fit prediction

Fit prediction is separate from measurement and visualization. Inputs should include:

- Approved body measurements and shape representation.
- Finished-garment dimensions.
- Ease policy.
- Fabric stretch and drape properties.
- Fit preference.
- Garment construction.

The output should identify body-region confidence and limitations. It must not claim perfect fit or production feasibility.

## Contract rules

1. Training, evaluation, and inference environments are separate.
2. Model and data versions are recorded.
3. Participant identities are excluded from inference/logging payloads.
4. Held-out evaluation is not used for tuning.
5. A service may return abstention rather than a fabricated value.
6. Every model endpoint reports its model and contract versions.
