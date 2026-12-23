# Fitloom visual-preview and actual-fit validation

**Status:** Protocol and blank data templates prepared; no preview generation or participant pilot has been run.

Keep the two evidence tracks separate:

1. **Preview realism** evaluates an image against a reference and written request. It is not fit evidence.
2. **Measurement/garment fit** compares independently taken measurements and, if a garment is made, the wearer's reported/observed fit. It is not preview realism.

Do not enter invented outputs, ratings, participants, tolerances, or outcomes. A blank cell means not tested, not zero.

## Preview realism

Use the fixed 10-case test set in [`PREVIEW_REALISM_TEST_CASES.csv`](./PREVIEW_REALISM_TEST_CASES.csv). Each `lehenga-01` through `lehenga-12` reference ID maps to the correspondingly numbered image in the Lehenga category. It has two independent reviewer score columns for:

- Requested colour preserved (0 no, 1 partly, 2 yes).
- Key garment details preserved (0 no, 1 partly, 2 yes).
- Silhouette match (0 no, 1 partly, 2 yes).
- Major visible defect count and description.
- Overall usefulness (1-5).

Record outputs only in access-controlled storage. Put an opaque result reference in the CSV; do not check generated body images into source control. Review disagreement and failure types rather than averaging away defects. Image generation is not connected, so all ten cases currently have `Blocked` status and no ratings.

## Measurement and garment fit

Before recruiting participants:

1. Obtain a trained tailor's written approval of the measurement landmarks and method for each intended garment.
2. Have that tailor enter garment-specific tolerance values and their rationale in [`TAILOR_MEASUREMENT_TOLERANCES.csv`](./TAILOR_MEASUREMENT_TOLERANCES.csv). Do not substitute the broad frontend input guardrails for tailoring tolerances.
3. Prepare a participant-facing explanation and consent process reviewed by the project owner. Consent should be explicit, voluntary, and separate for any photo capture or reuse. This file is an engineering protocol, not a legal consent form.
4. Use participant codes only. Store consent records, contact information, photos, and measurements in a restricted location outside Git/source control. Avoid collecting photos unless a separate test question requires them.
5. With consent, record app-entered values and an independent tailor's values using the same unit and agreed protocol. Calculate absolute error as `|app value - tailor value|`; mark whether each result meets the pre-agreed, measurement-specific tolerance.
6. If a garment is made, record fit outcomes separately, with participant consent. Document method, garment type, and limitations.

The pilot template [`MEASUREMENT_FIT_PILOT.csv`](./MEASUREMENT_FIT_PILOT.csv) intentionally contains headers only. Do not add real personal data to this repository.

## Current evidence status

- Image-generation provider: not selected or integrated; no keys or body images are sent to a provider.
- Preview realism cases: 10 specified, 0 generated, 0 reviewed.
- Tailor-approved measurement protocol/tolerances: not recorded.
- Participant pilot: not run; no participant data recorded in this repository.
- Produced garments and real fit outcomes: not recorded.
- Customer interviews and willingness-to-pay evidence: not recorded here.

Report these as unavailable/not tested, not as passing results or measured zero error.
