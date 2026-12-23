# Garment Taxonomy and Measurement Requirements

## Design rule

Garment categories must be configuration data or domain hierarchy, not chains of UI/API `if` statements. Body measurements describe the person; garment measurements describe the finished garment; ease is the intended difference between them.

## Current implementation

The backend catalogue is configured in `backend/Fitloom.Api/appsettings.json` and served by `/api/measurement-catalogue`. It currently contains 20 garment categories and 28 measurement definitions, with validation for duplicate keys and unknown measurement or parent references. New categories and definitions can be added through configuration and are covered by a service test.

The 20 entries are a broad initial set with a configurable regional-traditional category, not a claim that every regional garment has been individually enumerated. The extensible catalogue can represent additional categories without code changes.

Profile persistence preserves the seven legacy typed fields and optional height/weight, and also accepts additional configured measurements by stable key when they are marked `manual-supported` and have plausibility bounds. Responses include each saved key and unit. Unknown, planned, or out-of-range additional values are rejected. Planned definitions remain metadata only; this does not enable camera inference or establish that a value is validated for garment fit or tailor-approved.

## Category hierarchy

```text
Garment
├── Traditional
│   ├── Saree
│   ├── Blouse
│   ├── Lehenga / choli / skirt set
│   ├── Anarkali
│   ├── Salwar kameez
│   ├── Churidar
│   ├── Straight suit
│   ├── A-line suit
│   ├── Sharara
│   ├── Gharara
│   ├── Kurti
│   ├── Kurta
│   ├── Kurta set
│   ├── Ethnic gown
│   └── Regional/traditional (configurable subtype)
├── Indo-western
├── Dress
│   ├── Western dress
│   └── Ethnic dress
└── General/configurable
```

Each category/subcategory is identified by a stable key. Names and UI labels may be translated or changed without altering data contracts.

## Catalogue record

A garment-definition record should contain:

- Stable category/subcategory key.
- Display name and aliases.
- Required body-measurement keys.
- Optional body-measurement keys.
- Garment-construction dimension keys.
- Intended-fit/ease policy reference.
- Length and silhouette attributes.
- Fabric/drape attributes.
- Construction/customization attributes.
- Capture-view requirements.
- Manual-measurement instructions.
- Preview requirements.
- Tailoring-note template.
- Tailor/rule provenance and review version.
- Active/deprecated status.

## Initial body-measurement catalog

The profile-save implementation retains the existing seven keys while the catalogue defines additional keys outside service code:

- `chest`, `waist`, `hips`
- `shoulder`, `arm`
- `blouseLength`, `skirtLength`

The extended catalogue should include:

- Neck circumference.
- Underbust circumference.
- Upper-hip and full-hip circumferences.
- Armhole circumference.
- Upper-arm, elbow, wrist, and sleeve-length measurements.
- Front and back torso lengths.
- Waist-to-floor, inseam, and outseam.
- Thigh, knee, calf, and ankle circumferences.
- Rise/crotch-related fields only after a validated protocol exists.

No item is added to a garment requirement unless:

1. The anatomical or garment landmark is defined.
2. The unit and storage key are stable.
3. The measurement path/plane is documented.
4. The capture evidence needed is documented.
5. Plausibility and tailoring tolerances are specified.
6. The garment rule has been reviewed by a qualified tailor.

## Initial garment requirements

These are provisional integration requirements, not tailoring facts:

| Garment | Required body measurements | Common optional measurements |
|---|---|---|
| Lehenga / choli / skirt set | waist, hips, skirtLength | rise, thigh, knee, calf |
| Blouse | chest, underbust, shoulder, arm, blouseLength | neck, armhole, upperArm |
| Saree blouse | chest, underbust, shoulder, blouseLength | arm, neck, armhole |
| Anarkali | chest, waist, hips, shoulder, skirtLength | blouseLength, arm, wrist |
| Salwar kameez | chest, waist, hips, shoulder, arm, ankle/outseam | neck, armhole, thigh |
| Straight/A-line suit | chest, waist, hips, shoulder, garment length | arm, sleeve length |
| Sharara/Gharara | waist, hips, waist-to-floor, thigh/knee/calf as selected | inseam/outseam |
| Kurti/Kurta | chest, waist, hips, shoulder, garment length | arm, sleeve, wrist |
| Dress | chest, waist, hips, shoulder, dress length | underbust, torso, arm |

Qualified tailor/domain review is required before these lists become validation rules.

## Extensibility

Adding a garment:

1. Add a stable category key.
2. Add or reuse measurement catalogue entries.
3. Define required/optional measurements.
4. Define ease and construction policies by garment and fit intent.
5. Define preview and capture requirements.
6. Add validation and tests.
7. Document provenance and review status.

Do not modify core measurement persistence just to support a new garment.
