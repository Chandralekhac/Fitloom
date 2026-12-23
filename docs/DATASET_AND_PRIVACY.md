# Dataset and Privacy Design

## Status

No real participant images or measurements are approved or collected by this repository. Synthetic fixtures may test contracts and calculations only.

## Data minimization

Collect only fields needed for the approved study or product function:

- Pseudonymous participant/sample ID.
- Capture session ID.
- Capture view and device metadata needed for the protocol.
- Consent record and consent version.
- Reference measurements and protocol version.
- Measurement units and measurer pseudonyms.
- Dataset split and annotation version.
- Model/data provenance and quality-review status.
- Retention/deletion status.

Do not store names, contact details, addresses, birth dates, raw tokens, or free-text notes in the study manifest.

## Identity separation

Maintain a restricted identity-link table outside the model dataset. The sample dataset should contain only pseudonymous IDs. Access to the identity map should require separate approval and logging.

The current browser measurement profile is anonymous and browser-held. It is not an approved production identity or authorization system.

## Consent

Before collection, define and approve:

- Plain-language purpose.
- Exact measurements and images collected.
- Use for model training and evaluation.
- Who may access the data.
- Storage region and encryption.
- Retention duration.
- Revocation and deletion process.
- Whether participation affects service eligibility.
- Adult and guardian-consent rules, if minors are studied.

Ordinary customer camera sessions must not opt the participant into training by default.

## Storage

Preferred production controls:

- Encrypted storage at rest and in transit.
- Private object storage or restricted database volumes.
- Separate service credentials with least privilege.
- Participant data isolated from public assets and source control.
- Immutable audit events for approved access.
- Tested deletion propagation across primary storage, backups, derived embeddings, exports, and model datasets.
- Retention exceptions or deletion hold rules documented separately by legal/security review.

Do not create a cloud bucket or upload workflow without explicit approval.

## Dataset splits

Dataset records from the same participant must not cross training, validation, and test splits. The pose manifest validator rejects this participant leakage. Future measurement and visualization datasets use the same rule.

Required split metadata:

- `train`, `validation`, `test`.
- Protocol and annotation versions.
- Source/evidence label.
- Capture-condition labels.
- Exclusion reason and missing-data status.

## Model use

No ordinary user image is used for training. Any study image or measurement used for model development is governed by explicit consent and private storage.

Model artifacts must not contain or expose participant identity. Trained weights should be subject to artifact integrity, access, retention, and deletion review.

## Deletion workflow

The future deletion workflow must cover:

- Participant profile and linked measurements.
- Images and derived crops/embeddings.
- Capture metadata.
- Consent records according to the approved legal/retention policy.
- Trained-dataset inclusion and whether retraining/deletion propagation is required.
- Audit evidence that deletion completed.

The app should clearly disclose that browser-only deletion may not remove an approved server-side account or study record if those systems are introduced later.
