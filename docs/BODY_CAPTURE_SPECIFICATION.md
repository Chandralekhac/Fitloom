# Body Capture Specification

## Supported workflow

1. Adult consent and user preparation.
2. Camera setup and permission.
3. Four-view guidance: front, left, back, right.
4. Browser-side pose framing and stability guidance.
5. Capture review and manual retake.
6. Capture metadata save.
7. Explicit processing status.
8. Manual measurement entry and review.

## Skin-fit clothing target

The target example is close-fitting activewear: a snug sleeveless/short-sleeve top and leggings, with fabric following the torso, hips, and legs without drape, folds, or padding. This is a desired capture condition, not a medical or body-shape classification.

The current browser check samples the front-view person silhouette against pose landmarks. It is an experimental screen only; it cannot reliably distinguish garments from the body segmentation mask and must not be represented as a trained or validated clothing classifier.

## Implemented behavior

- Live frames are processed only in the browser.
- No still photos or video are uploaded or persisted.
- Required view names are front, left, back, and right.
- Framing, stability, confidence, lighting, and blur metadata are validated by the capture-readiness service.
- Guided rotation video is explicitly unsupported.
- Automatic measurement is disabled regardless of capture metadata.

## Limitations

Browser landmarks are heuristics, not validated capture-quality or body-measurement evidence. Camera distance, focal length, scale, body shape, and metric reconstruction are not proven.
