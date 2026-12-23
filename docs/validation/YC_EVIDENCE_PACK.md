# Fitloom early evidence pack

**Snapshot:** 19 October 2026. This is a factual inventory of prototype capability and evidence gaps, not a claim of product-market fit.

## Problem and focus

- **Problem hypothesis:** Customers and tailors may benefit from a clearer way to communicate custom ethnic-wear design intent and measurement requirements.
- **Initial product focus:** Women's ethnic wear, starting with lehenga/blouse reference selection and a written design brief.
- **Evidence basis:** No customer interviews, willingness-to-pay research, or pilot results are recorded in this repository. Validate the problem before claiming demand.

## What the prototype currently does

- Uses the existing user-provided Lehenga image files in the Lehenga category only. No images were added or downloaded. Source/licence/model-release metadata is not recorded; permission must be confirmed before public release. See the [image inventory](../../frontend/public/images/ethnic-wear/SOURCES.md).
- Lets a user select a reference, filter the small collection, write a design brief, and save it through the existing design API.
- Supports manual session-only measurement entry, explicit cm/in conversion, and editable review.
- Shows a clearly labelled unavailable concept-preview placeholder and session-only correction note.
- Does not generate an image, verify a person's measurements, make a garment, or confirm actual fit.

## Evidence dashboard

| Evidence | Recorded result |
|---|---|
| Customer interviews | Not recorded |
| User tests | Not recorded |
| Preview cases specified | 10 |
| Generated preview cases / ratings | 0 / not tested; provider not connected |
| Tailor-approved measurement method and tolerances | Not recorded |
| Independent measurement pilot participants | 0 recorded; pilot not run |
| Garments produced and assessed | Not recorded |

## Highest risks and next evidence

1. **Reference imagery fit for public presentation:** source/licence and model-release metadata for the provided photos is unknown. Confirm permission before public release and do not send photos to an AI provider without separate rights/privacy review.
2. **Preview fidelity/privacy:** choose a provider only after reviewing cost, data retention, training use, and deletion terms; keep credentials server-side. Run and score the fixed preview set with two reviewers.
3. **Measurement/actual fit:** obtain tailor-reviewed landmarks/tolerances, then run a consented pilot. Do not infer accuracy from the UI's range checks.
4. **Customer demand:** conduct and document interviews, user tests, and willingness-to-pay research without collecting unnecessary personal data.

See [`VALIDATION_PROTOCOL.md`](./VALIDATION_PROTOCOL.md) for separate preview and fit procedures and blank data templates.
