# Measurement contract

This contract describes the current manual form for women's ethnic-wear design drafts. It is a provisional data-entry guide, not a tailor-approved size chart or a guarantee that a garment can be constructed from these values.

## Units and sources

- Circumference and length values use centimetres (cm); height uses centimetres and weight uses kilograms (kg).
- The form may display centimetres or inches. Convert at the boundary with `1 in = 2.54 cm`; retain canonical values without rounding and round only values shown to the user.
- Existing garment-measurement frontend keys are listed below. The API stores one row per key in `Measurements`, grouped by a `MeasurementProfile`; each row's unit matches the value (`cm` or `kg`).
- `manual`: entered by the customer with a tape.
- `camera-assisted-manual`: a customer provided height and weight, completed front, left-side, back, and right-side positioning checks, then entered or confirmed each garment measurement. The current flow does not capture still photos or calculate values.
- `tailor_verified`: measured or checked by a trained tailor, with the verifier and date recorded by a future authenticated workflow.
- Values from both current sources remain unverified and are not tailoring-grade. The live camera feed is processed on-device for provisional framing guidance; no still photos are captured or uploaded.
- For an approved camera-assisted profile, `heightCm` and `weightKg` are stored alongside the garment measurements. They are collected before camera capture but persisted only after the user reviews the values and gives explicit profile-storage consent.
- The current browser prototype saves approved measurements in PostgreSQL under a randomly generated anonymous profile. A random access token is stored in this browser's local storage; the database stores only its SHA-256 hash. This is not a signed-in account and does not provide account recovery or cross-device sync.

The ranges below are broad plausibility checks to catch entry mistakes. They are not medical ranges, fit allowances, manufacturing tolerances, or validated limits. A trained tailor must confirm a garment's required measurements before production.

| Current key | Meaning and landmarks | Range (cm) | Required now | Consistent measuring method |
|---|---|---:|---|---|
| `chest` | Bust/chest circumference at the fullest bust level | 40–200 | Yes | Stand relaxed in light clothing. Pass a soft tape around the fullest bust and across the back, level with the floor. Keep it comfortably snug; do not compress the body. |
| `waist` | Natural-waist circumference, not a trouser or skirt waistband | 30–200 | Yes | Find the natural waist between the ribs and hips (bend sideways to locate the crease). Measure around it without tightening the tape. |
| `hips` | Full hip/seat circumference | 40–220 | Yes | Stand with feet together. Measure around the fullest seat/hip area, keeping the tape level and untwisted. |
| `shoulder` | Back shoulder width, shoulder tip to shoulder tip | 20–80 | Yes | With help, locate each acromion/shoulder tip and measure across the back following the body contour. Do not measure around the shoulders. |
| `arm` | Sleeve length, shoulder tip to intended sleeve end | 10–100 | Yes | Keep the arm slightly bent. Measure from the shoulder tip over the elbow to the requested sleeve end. This is not arm circumference. |
| `blouseLength` | Blouse body length from high shoulder point to intended hem | 20–100 | Yes | Measure from the high shoulder point beside the neck, over the bust, to the chosen blouse hem. Confirm the front/back hem design with the tailor. |
| `skirtLength` | Lehenga/skirt length from intended waistband position to hem | 30–180 | Yes | Wearing planned footwear, measure vertically from the intended waistband position to the desired hem. Confirm whether the waistband or underskirt changes that point. |

The blouse length, skirt length, sleeve design, darts, ease, neckline, waist placement, and construction details are garment-specific. This list does not imply that seven body/draft values are sufficient for tailoring.

## Validation and persistence status

The form requires finite, positive numbers within the broad per-field limits above. Invalid input is shown beside its field. The app persists canonical-centimetre values through the measurement profile API only after the user reviews and confirms them. The API revalidates the field-specific bounds and requires an adult/consent attestation, recording the consent text version and UTC timestamp with the profile. These are client declarations, not verified identity or age checks. Saved profiles can be loaded on the same browser and deleted from the measurement screen.

The current profile ID is not a password; possession of both the ID and the browser-held access token is required to read, change, or delete a profile. Do not log either value. This anonymous-access prototype is not a replacement for authenticated account ownership and must not be treated as production-ready. Add account ownership and recovery only with an approved authentication design.

## Camera and privacy requirements

Automatic body measurement is not implemented and its accuracy is **NOT VALIDATED**. The camera screen uses a pretrained MediaPipe pose landmark model in the browser for provisional framing feedback. It estimates near/far from the detected body's relative height in the frame and can prompt the user to move back, come closer, or re-center. It does not measure physical distance in metres, verify camera height, reliably validate the requested front/side/back orientation, or calculate body measurements. The task model is downloaded from Google's public model host; live frames are processed locally and are not sent to that host or Fitloom's API. The browser camera is used only after explicit adult opt-in. Still photos are not captured or stored. Do not describe framing guidance as validated measurement or claim measurement accuracy.

Saving a measurement profile requires an adult self-confirmation and explicit consent. Under-18 profile saving and camera capture are blocked until a verified parent/guardian consent flow is available. The current anonymous profile is not account-protected and is not suitable for production use.

The Fitloom-owned pose model, image storage, and model-training pipeline are not implemented. Height, weight, and additional camera angles alone do not produce accurate circumferences. A Fitloom-owned model must be trained, run on-device, and validated against a separately consented study before pose estimates are treated as ready. Only separately consented study images may be retained under an approved protocol; ordinary customer camera sessions must not be used for training or stored. A separate measurement estimator must be validated against consented, tailor-measured references before measurements are shown.

After measurement approval and save, the app shows the selected garment reference alongside the saved measurement summary. This is not a virtual try-on, does not render the garment on the customer, and makes no fit or appearance prediction. A true try-on requires a separately designed and validated rendering/model workflow with explicit handling of the customer's photo.

Do not upload/store raw frames without separately approved informed opt-in, a provisioned private storage target, retention/deletion controls, and documented privacy/security review. Do not log images, body measurements, tokens, or secrets. Use transport encryption, least-privilege access, deletion controls, and a documented threat/privacy review before collecting real body data.

Evaluate three different things independently:

1. **Preview realism:** whether a visual preview resembles the intended design.
2. **Measurement accuracy:** agreement between a measurement method and consistently taken reference measurements.
3. **Garment fit:** fit of a physically constructed garment, assessed separately by qualified reviewers and the wearer.

Passing one track is not evidence that another track passes.
