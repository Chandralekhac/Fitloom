import unittest

from pipeline import FitloomMeasurementPipeline


class PipelineTests(unittest.TestCase):
    def test_empty_capture_abstains(self) -> None:
        result = FitloomMeasurementPipeline().process([])
        self.assertFalse(result.available)
        self.assertEqual({}, result.measurements)
        self.assertEqual("insufficient-captures", result.status)

    def test_uncalibrated_capture_abstains(self) -> None:
        result = FitloomMeasurementPipeline().process(
            ["front"],
            {"method": "none"},
        )
        self.assertFalse(result.available)
        self.assertEqual("uncalibrated", result.status)

    def test_missing_validated_provider_abstains(self) -> None:
        result = FitloomMeasurementPipeline().process(
            ["front"],
            {"method": "fiducial"},
        )
        self.assertFalse(result.available)
        self.assertEqual("not-ready", result.status)
        self.assertEqual({}, result.measurements)


if __name__ == "__main__":
    unittest.main()
