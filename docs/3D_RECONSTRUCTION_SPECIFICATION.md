# 3D Reconstruction Specification

## Interface

The reconstruction and measurement stages are isolated behind provider interfaces. A provider must accept capture data plus calibration and return a reconstruction before a measurement provider may extract values.

## Implemented

- Modular Python pipeline contract.
- Calibration declaration and abstention.
- Missing-provider abstention.
- Missing-capture and uncalibrated-capture abstention.
- Backend calculation endpoint that cannot emit automatic values.

## Not implemented

- Segmentation.
- Multi-view alignment.
- Metric scale recovery.
- Camera calibration.
- Body mesh generation.
- Cross-sectional geometry.
- Circumference or landmark-distance extraction.

No average human model or generic image-generation output is substituted for a real reconstruction.
