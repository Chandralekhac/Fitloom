# Fitloom Pose Guide v1

## What we should build first

The immediate prototype uses a pretrained MediaPipe Pose Landmarker in-browser to provide provisional near/far and centering feedback. It is not Fitloom-owned and does not determine physical distance or verify the requested viewing angle.

The long-term goal is a Fitloom-owned, on-device **pose-guidance model**, before attempting to estimate body measurements. Its first job is to tell whether the user is in the requested camera view and framed well enough to capture:

- Detect one person's body landmarks and whether the head and feet are in frame.
- Classify the view as front, left side, back, right side, or uncertain.
- Check framing and the requested neutral stance; treat uncertain predictions as not ready.
- Require a short stable interval, confirm the position without retaining a photo, and automatically advance to the next view.
- Speak concise corrections such as “step back,” “move left,” or “turn to your right.” Use browser speech synthesis; provide equivalent visible instructions and a mute control.

The initial model must **not** produce circumference or garment measurements. Pose guidance and measurement estimation are separate models and require separate evidence.

## Proposed model

Train a compact convolutional model from scratch for browser inference. Use a multi-task output:

1. Heatmaps for the 17 COCO-format body landmarks.
2. View classification: front, left, back, right, and unknown.
3. Framing/stance quality labels needed by the capture flow.

Apply temporal smoothing and a hold-still interval in application code. Only advance after the requested view, framing checks, and stability checks all pass. If confidence is low, pause and tell the user what to correct instead of guessing. Automatic camera-distance or camera-height measurement is out of scope for this model; those remain setup instructions unless separately instrumented.

Both the interim detector and eventual Fitloom model must run on the device. Live frames must not be sent to Fitloom's API, logged, or retained after the capture flow. The current flow does not create still-image captures. Do not reuse ordinary customer camera sessions for training. The interim task model is downloaded from Google's public model host; this model download does not upload camera frames.

## Training data needed

Training cannot produce useful weights until an approved dataset exists. The selected data path is a separately consented Fitloom study only; do not use public datasets or ordinary customer camera sessions. The manifest format is [annotations.schema.json](../ml/pose-guidance/annotations.schema.json). Study consent must explicitly cover image capture, annotation, model training, access, and retention/deletion.

Study images and labels must be stored in a restricted location outside the repository. Do not commit image data, participant mappings, consent records, trained checkpoints, or exported model files. Every sample is assigned to `train`, `validation`, or `test`; the validator rejects a participant appearing in multiple splits and requires all three splits. Include variation in body shape, skin tone, clothing, lighting, camera placement, and mobility; document gaps and limitations.

The initial Python utility validates the pose-guidance manifest shape and verifies image references remain inside the private dataset directory and outside the repository. It does not train a model, collect consent, prove that identifiers are truly pseudonymous, inspect image content, or verify annotation correctness. The repository currently contains no study images or trained weights. Do not put names, contact details, or other identifying information in IDs or manifests; those checks remain explicit study and human-review responsibilities.

The initial Python utility validates the manifest shape and verifies image references remain inside the private dataset directory and outside the repository. It does not collect consent, prove that identifiers are truly pseudonymous, inspect image content, or verify annotation correctness. Do not put names, contact details, or other identifying information in IDs or manifests; those checks remain explicit study and human-review responsibilities.

Run the validator in PowerShell after creating a consented study dataset outside the repository:

```powershell
& $python ml\pose-guidance\validate_dataset.py "$env:USERPROFILE\FitloomStudy\manifest.json" --dataset-root "$env:USERPROFILE\FitloomStudy"
```

Keypoints use the standard COCO-17 order: nose; left/right eye; left/right ear; left/right shoulder; left/right elbow; left/right wrist; left/right hip; left/right knee; left/right ankle. Coordinates are normalized to the image dimensions; visibility is `0` not labelled, `1` labelled but occluded, or `2` visible. Keep `left` and `right` anatomical (the participant's sides), not screen sides.

Before collecting images, Fitloom still needs an approved study protocol specifying who may participate, how separate informed consent and withdrawal will work, who may access the data, where it is encrypted and stored, and the retention/deletion schedule. Do not collect study images until those controls are established. Study images are not the ordinary customer camera flow: normal captures must remain transient and must not be used for training. This engineering document is not a consent form.

## Acceptance before camera integration

Evaluate on held-out participants and report per-view confusion, missed-person rate, false-ready rate, framing errors, and latency on representative devices. Prioritize a low false-ready rate: a wrong view must not trigger an automatic capture. Set numeric release thresholds before evaluating the held-out test set; do not claim readiness or accuracy until the results meet those thresholds.

The intended customer experience is hands-free after setup: the phone stays on a stable surface or stand, the user steps into view, and the app gives spoken and visible corrections such as “step back” or “turn to your left.” Once the requested angle is provisionally classified and remains steady, the app confirms the position and prompts the next angle without saving a photo. It never requires the user to reach for the phone to press shutter or next. Keep a visible pause/exit control and a non-speech alternative.

The current frontend uses live on-device pose landmarks to estimate whether the person appears too close, too far, off-center, or not fully in frame. It speaks these corrections and confirms/advances automatically after the detected full-body framing is stable. A rough landmark heuristic also guides front/left/back/right turns and blocks confirmation when the detected view differs from the requested one. This interim orientation check and the framing thresholds are unvalidated heuristics; they do not measure physical distance. The current flow does not capture images or calculate body measurements. Do not represent this interim flow as a validated pose or measurement system.

Only after that evaluation should the frontend integrate an exported model for local inference, automatic capture/advance, and spoken feedback. Until then, the current capture UI cannot provide real pose detection, reliable spoken corrections, or automatic advancement; do not simulate these with timers or image heuristics.

## Later: measurement model

A separate measurement estimator will require appropriately consented images or other validated inputs paired with independent tailor/tape reference measurements for every target value, camera calibration, a locked capture and annotation protocol, and held-out participant validation. The pose-guidance manifest does not contain these body-measurement labels, and its validator is not a measurement-model training pipeline. Height and weight alone do not determine circumferences. Do not show camera-derived measurements until a separate model passes its own evaluation and the user can review and correct every value.
