"""Modular Fitloom pose/capture/reconstruction pipeline contracts.

This module intentionally refuses to produce body measurements without a
validated reconstruction and calibrated measurement provider.
"""

from dataclasses import dataclass
from typing import Any, Protocol


@dataclass(frozen=True)
class PipelineResult:
    status: str
    available: bool
    warnings: tuple[str, ...]
    measurements: dict[str, float]


class ReconstructionProvider(Protocol):
    def reconstruct(self, captures: list[Any], calibration: dict[str, Any]) -> Any:
        ...


class MeasurementProvider(Protocol):
    def extract(self, reconstruction: Any) -> dict[str, float]:
        ...


class FitloomMeasurementPipeline:
    def __init__(
        self,
        reconstruction_provider: ReconstructionProvider | None = None,
        measurement_provider: MeasurementProvider | None = None,
    ) -> None:
        self.reconstruction_provider = reconstruction_provider
        self.measurement_provider = measurement_provider

    def process(
        self,
        captures: list[Any],
        calibration: dict[str, Any] | None = None,
    ) -> PipelineResult:
        if not captures:
            return PipelineResult(
                "insufficient-captures",
                False,
                ("No validated captures were supplied.",),
                {},
            )
        if calibration is None or calibration.get("method") in (None, "none"):
            return PipelineResult(
                "uncalibrated",
                False,
                ("Metric reconstruction requires valid scale calibration.",),
                {},
            )
        if self.reconstruction_provider is None or self.measurement_provider is None:
            return PipelineResult(
                "not-ready",
                False,
                (
                    "No validated reconstruction and measurement provider is installed.",
                    "No pose landmarks were converted into arbitrary measurements.",
                ),
                {},
            )

        reconstruction = self.reconstruction_provider.reconstruct(
            captures,
            calibration,
        )
        measurements = self.measurement_provider.extract(reconstruction)
        return PipelineResult("provider-result", True, (), measurements)
