# Measurement Engine Specification

## Sources

Measurements may be manual, camera-assisted-manual, auto-derived only by a future validated provider, or manual-corrected.

## Implemented behavior

- Key/value measurement catalogue.
- Plausibility-range validation.
- Canonical centimetre storage for body measurements.
- Inch-to-centimetre conversion at input/correction boundaries.
- Source, capture session, model version, confidence, verification status, and recording timestamps.
- Individual manual correction endpoints.
- Correction history with original and corrected values.
- Explicit automatic calculation abstention.

## Unavailable behavior

The system does not derive circumference values from pose coordinates or 2D landmarks. It does not generate estimated values when calibration or reconstruction is absent.
