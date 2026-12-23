import argparse
import json
import math
import re
import sys
from pathlib import Path, PurePosixPath, PureWindowsPath
from typing import Any


KEYPOINT_COUNT = 17
VIEWS = {"front", "left", "back", "right", "unknown"}
QUALITY_FIELDS = {
    "headVisible",
    "feetVisible",
    "centered",
    "armsSeparated",
    "neutralStance",
}
IDENTIFIER_PATTERN = re.compile(r"^[a-zA-Z0-9._-]+$")
MANIFEST_FIELDS = {
    "schemaVersion",
    "datasetId",
    "rightsBasis",
    "consentProtocolVersion",
    "participantSplitPolicy",
    "samples",
}
SAMPLE_FIELDS = {
    "sampleId",
    "participantId",
    "imagePath",
    "split",
    "view",
    "quality",
    "keypoints",
}


def _is_inside(path: Path, parent: Path) -> bool:
    try:
        path.relative_to(parent)
        return True
    except ValueError:
        return False


def validate_manifest(
    document: Any,
    dataset_root: Path,
    repository_root: Path,
) -> list[str]:
    errors: list[str] = []
    root = dataset_root.resolve()
    repo = repository_root.resolve()
    if _is_inside(root, repo):
        return ["dataset root must be outside the repository"]

    if not isinstance(document, dict):
        return ["manifest must be a JSON object"]

    if set(document) != MANIFEST_FIELDS:
        errors.append("manifest fields do not match the dataset contract")
    if document.get("schemaVersion") != "1.0":
        errors.append("unsupported schema version")
    if not _valid_identifier(document.get("datasetId")):
        errors.append("dataset identifier is invalid")
    if document.get("rightsBasis") != "separately-consented-fitloom-study":
        errors.append("only separately consented Fitloom study data is accepted")
    if not _non_empty_string(document.get("consentProtocolVersion")):
        errors.append("consent protocol version is required")
    if document.get("participantSplitPolicy") != "participant-disjoint":
        errors.append("participant-disjoint splits are required")

    samples = document.get("samples")
    if not isinstance(samples, list) or not samples:
        errors.append("manifest must contain at least one sample")
        return errors

    sample_ids: set[str] = set()
    participant_splits: dict[str, str] = {}
    observed_splits: set[str] = set()
    for index, sample in enumerate(samples):
        prefix = f"sample {index + 1}"
        if not isinstance(sample, dict):
            errors.append(f"{prefix} must be an object")
            continue
        if set(sample) != SAMPLE_FIELDS:
            errors.append(f"{prefix} fields do not match the dataset contract")

        sample_id = sample.get("sampleId")
        if not _valid_identifier(sample_id):
            errors.append(f"{prefix} identifier is invalid")
        elif sample_id in sample_ids:
            errors.append(f"{prefix} identifier is duplicated")
        else:
            sample_ids.add(sample_id)

        participant_id = sample.get("participantId")
        if not _valid_identifier(participant_id):
            errors.append(f"{prefix} participant identifier is invalid")
        else:
            split = sample.get("split")
            if not isinstance(split, str) or split not in {"train", "validation", "test"}:
                errors.append(f"{prefix} data split is invalid")
            else:
                observed_splits.add(split)
                previous_split = participant_splits.setdefault(participant_id, split)
                if previous_split != split:
                    errors.append("a participant appears in more than one data split")
        _validate_image_path(sample.get("imagePath"), root, repo, prefix, errors)

        view = sample.get("view")
        if not isinstance(view, str) or view not in VIEWS:
            errors.append(f"{prefix} view label is invalid")
        _validate_quality(sample.get("quality"), prefix, errors)
        _validate_keypoints(sample.get("keypoints"), prefix, errors)

    if observed_splits != {"train", "validation", "test"}:
        errors.append("train, validation, and test splits must all be present")

    return errors


def _valid_identifier(value: Any) -> bool:
    return isinstance(value, str) and IDENTIFIER_PATTERN.fullmatch(value) is not None


def _non_empty_string(value: Any) -> bool:
    return isinstance(value, str) and bool(value.strip())


def _validate_image_path(
    value: Any,
    dataset_root: Path,
    repository_root: Path,
    prefix: str,
    errors: list[str],
) -> None:
    if not isinstance(value, str) or not value:
        errors.append(f"{prefix} image reference is invalid")
        return

    relative_path = PurePosixPath(value)
    if (
        relative_path.is_absolute()
        or PureWindowsPath(value).drive
        or "\\" in value
        or ".." in relative_path.parts
        or not relative_path.parts
    ):
        errors.append(f"{prefix} image reference must be a safe relative path")
        return

    image_path = dataset_root.joinpath(*relative_path.parts)
    try:
        resolved_image = image_path.resolve(strict=True)
    except OSError:
        errors.append(f"{prefix} image file is missing")
        return

    if not _is_inside(resolved_image, dataset_root):
        errors.append(f"{prefix} image reference escapes the dataset directory")
    elif _is_inside(resolved_image, repository_root):
        errors.append(f"{prefix} image file must be outside the repository")
    elif not resolved_image.is_file():
        errors.append(f"{prefix} image reference is not a file")


def _validate_quality(value: Any, prefix: str, errors: list[str]) -> None:
    if not isinstance(value, dict) or set(value) != QUALITY_FIELDS:
        errors.append(f"{prefix} quality labels do not match the dataset contract")
        return
    if any(not isinstance(label, bool) for label in value.values()):
        errors.append(f"{prefix} quality labels must be booleans")


def _validate_keypoints(value: Any, prefix: str, errors: list[str]) -> None:
    if not isinstance(value, list) or len(value) != KEYPOINT_COUNT:
        errors.append(f"{prefix} must contain exactly {KEYPOINT_COUNT} keypoints")
        return

    for keypoint_index, keypoint in enumerate(value):
        if not isinstance(keypoint, dict) or set(keypoint) != {"x", "y", "visibility"}:
            errors.append(f"{prefix} keypoint {keypoint_index + 1} has an invalid shape")
            continue

        for coordinate in ("x", "y"):
            coordinate_value = keypoint.get(coordinate)
            if (
                isinstance(coordinate_value, bool)
                or not isinstance(coordinate_value, (int, float))
                or not math.isfinite(coordinate_value)
                or not 0 <= coordinate_value <= 1
            ):
                errors.append(f"{prefix} keypoint {keypoint_index + 1} has invalid coordinates")
                break

        visibility = keypoint.get("visibility")
        if isinstance(visibility, bool) or visibility not in (0, 1, 2):
            errors.append(f"{prefix} keypoint {keypoint_index + 1} has invalid visibility")


def main() -> int:
    parser = argparse.ArgumentParser(
        description="Validate a private Fitloom pose-guidance dataset manifest."
    )
    parser.add_argument("manifest", type=Path)
    parser.add_argument("--dataset-root", required=True, type=Path)
    arguments = parser.parse_args()

    repository_root = Path(__file__).resolve().parents[2]
    manifest_path = arguments.manifest.resolve()
    if _is_inside(manifest_path, repository_root):
        print("Manifest must be stored outside the repository.", file=sys.stderr)
        return 2

    try:
        document = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError):
        print("Manifest could not be read as valid JSON.", file=sys.stderr)
        return 2

    errors = validate_manifest(document, arguments.dataset_root, repository_root)
    if errors:
        for error in errors:
            print(error, file=sys.stderr)
        return 1

    print(f"Dataset manifest is valid ({len(document['samples'])} samples).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
