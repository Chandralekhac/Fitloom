import tempfile
import unittest
from pathlib import Path

from validate_dataset import KEYPOINT_COUNT, validate_manifest


class ValidateManifestTests(unittest.TestCase):
    def setUp(self) -> None:
        self.temporary_directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.temporary_directory.cleanup)
        self.workspace = Path(self.temporary_directory.name)
        self.repository_root = self.workspace / "repository"
        self.dataset_root = self.workspace / "private-dataset"
        self.repository_root.mkdir()
        self.dataset_root.mkdir()
        (self.dataset_root / "front.jpg").write_bytes(b"test image placeholder")

    def make_manifest(self) -> dict:
        def make_sample(sample_id: str, participant_id: str, split: str) -> dict:
            return {
                "sampleId": sample_id,
                "participantId": participant_id,
                "imagePath": "front.jpg",
                "split": split,
                "view": "front",
                "quality": {
                    "headVisible": True,
                    "feetVisible": True,
                    "centered": True,
                    "armsSeparated": False,
                    "neutralStance": True,
                },
                "keypoints": [
                    {"x": 0.5, "y": 0.5, "visibility": 2}
                    for _ in range(KEYPOINT_COUNT)
                ],
            }

        return {
            "schemaVersion": "1.0",
            "datasetId": "study-v1",
            "rightsBasis": "separately-consented-fitloom-study",
            "consentProtocolVersion": "fitloom-study-v1",
            "participantSplitPolicy": "participant-disjoint",
            "samples": [
                make_sample("sample-001", "participant-train", "train"),
                make_sample("sample-002", "participant-validation", "validation"),
                make_sample("sample-003", "participant-test", "test"),
            ],
        }

    def test_requires_participant_disjoint_splits(self) -> None:
        manifest = self.make_manifest()
        second_sample = dict(manifest["samples"][1])
        second_sample["participantId"] = "participant-train"
        second_sample["split"] = "validation"
        manifest["samples"][1] = second_sample

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)

        self.assertIn("a participant appears in more than one data split", errors)

    def test_requires_all_three_splits(self) -> None:
        manifest = self.make_manifest()
        manifest["samples"] = manifest["samples"][:1]

        errors = validate_manifest(
            manifest,
            self.dataset_root,
            self.repository_root,
        )

        self.assertIn("train, validation, and test splits must all be present", errors)

    def test_accepts_valid_study_manifest_outside_repository(self) -> None:
        errors = validate_manifest(
            self.make_manifest(),
            self.dataset_root,
            self.repository_root,
        )

        self.assertEqual([], errors)

    def test_rejects_unapproved_data_source(self) -> None:
        manifest = self.make_manifest()
        manifest["rightsBasis"] = "licensed-public-dataset"

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)

        self.assertIn(
            "only separately consented Fitloom study data is accepted",
            errors,
        )

    def test_rejects_paths_that_escape_private_dataset(self) -> None:
        manifest = self.make_manifest()
        manifest["samples"][0]["imagePath"] = "../repository/front.jpg"

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)

        self.assertTrue(any("safe relative path" in error for error in errors))

    def test_rejects_non_string_view_label(self) -> None:
        manifest = self.make_manifest()
        manifest["samples"][0]["view"] = ["front"]

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)

        self.assertIn("sample 1 view label is invalid", errors)

    def test_rejects_image_root_inside_repository(self) -> None:
        dataset_root = self.repository_root / "dataset"
        dataset_root.mkdir()

        errors = validate_manifest(
            self.make_manifest(),
            dataset_root,
            self.repository_root,
        )

        self.assertIn("dataset root must be outside the repository", errors)

    def test_rejects_malformed_keypoint_count(self) -> None:
        manifest = self.make_manifest()
        manifest["samples"][0]["keypoints"].pop()

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)

        self.assertTrue(any("exactly 17 keypoints" in error for error in errors))

    def test_does_not_disclose_identifiers_or_paths_in_errors(self) -> None:
        manifest = self.make_manifest()
        manifest["samples"][0]["imagePath"] = "private-photo.jpg"
        manifest["samples"][0]["participantId"] = "participant-sensitive"

        errors = validate_manifest(manifest, self.dataset_root, self.repository_root)
        message = " ".join(errors)

        self.assertNotIn("private-photo.jpg", message)
        self.assertNotIn("participant-sensitive", message)


if __name__ == "__main__":
    unittest.main()
