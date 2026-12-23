# Measurement accuracy validation

## Metric and decision rule

For each measurement and source separately:

`APE (%) = abs(measured_cm - reference_cm) / reference_cm * 100`

A paired observation passes when APE is at most 2%. The reported pass rate is the number of valid paired observations at or below 2%, divided by valid paired observations for that measurement and source. The existing evaluator's `PASS` means only that this descriptive rate is at least 98% with at least 30 distinct cases. It is a screening result, not evidence that the underlying population accuracy is at least 98%, a release authorization, or a statistical guarantee.

The evaluator reports sample count, invalid/missing pairs, distinct anonymised case count, mean and median absolute error in cm, 95th percentile absolute error when there are at least 20 valid pairs, pass rate, target status, and repeated multi-measurer agreement. Below 30 distinct cases for a measurement, target status is `NOT EVALUABLE` and a small-sample warning is emitted. Repeated readings do not increase the number of independent participants.

### Gate for any 98% accuracy claim

Before collecting or evaluating real data, a statistician and qualified tailoring reviewers must approve and preregister:

- The exact estimand: proportion of predictions within a measurement-specific tolerance.
- Measurement-specific tolerance and reference protocol.
- Participant population, devices, capture conditions, exclusions, abstentions, and missing-data handling.
- A locked participant-disjoint test set that is never used for training or model selection.
- A confidence-interval method and how simultaneous claims across measurements will be controlled.
- Minimum independent participant count per measurement and subgroup reporting.

As an illustration of why 30 cases is only a screening threshold: with zero failures, about 149 independent observations are needed for a one-sided 95% exact binomial lower confidence bound of at least 98% for one prespecified measurement. If claiming this for all seven current measurements with a simple Bonferroni family-wise adjustment, the corresponding zero-failure illustration is about 245 independent participants per measurement. These are planning calculations under an independent Bernoulli assumption, not a finalized protocol; clustering, exclusions, subgroup claims, prevalence, or any observed failures increase required sample size. Do not treat repeated measurements from one person as independent observations.

A defensible result must report the confidence interval and observed denominator, failures, abstentions, participant and subgroup coverage, and protocol version. The current PowerShell evaluator does not calculate confidence intervals or adjust for multiple comparisons, so it cannot by itself authorize a 98% claim.

Run the PowerShell evaluator from the repository root:

```powershell
.\scripts\Measure-Accuracy.ps1 -InputPath .\docs\fixtures\measurement-accuracy-synthetic.csv
```

The default source is `manual` and the default evidence label is synthetic. To evaluate a real, consented dataset, keep it outside Git and explicitly specify both `-Source` (`manual`, `camera_estimate`, or `tailor_verified`) and `-EvidenceLabel "CONSENTED ANONYMISED REFERENCE DATA"`. Never combine sources in one run. The CSV contains only anonymised case IDs and measurement pairs; do not include names, contact details, images, birth dates, addresses, or other identifying information.

Required CSV headers:

`EvidenceLabel,EvidenceLabelDisplay,CaseId,Measurement,Source,ReferenceCm,MeasuredCm,MeasurerId,Replicate`

`EvidenceLabel` must be `SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY` or `CONSENTED_ANONYMISED_REFERENCE_DATA`; `EvidenceLabelDisplay` must be the corresponding human-readable label (for synthetic fixtures: **SYNTHETIC — NOT EVIDENCE OF REAL-WORLD ACCURACY**). `ReferenceCm` and `MeasuredCm` must be positive finite centimetre values. `Measurement` must match a key in [the measurement contract](./measurement-contract.md). Use stable random pseudonyms for case and measurer IDs; `Replicate` distinguishes repeat sessions. The report never prints case or measurer IDs. Invalid or missing pairs for the selected source are counted and excluded from the error/pass-rate denominator.

For repeatability, collect at least two independent reference readings per case/measurement, record separate anonymised measurer IDs, and do not let measurers see one another's readings. The evaluator reports mean within-case spread between measurers by comparing each measurer's mean to the other measurers' means. Record repeat-session differences and resolve landmark/protocol disagreements before assessing an algorithm. Repeated observations from one participant are not independent participants; report both pair count and distinct case count.

## Consent-based protocol

1. Obtain documented, revocable informed consent before collecting any body measurements. State the purpose, exact fields, who can access them, storage location, retention/deletion schedule, and that participation is optional and unrelated to service eligibility.
2. Use adult participants unless a separately reviewed protocol authorizes otherwise. Keep the case-ID mapping separately under restricted access; never commit it or raw measurements to Git.
3. Use the same tape type, clothing condition, posture, landmarks, unit, and written procedure for each session. Train reference measurers and document training and protocol version.
4. Have two trained measurers take independent reference readings; repeat readings when a pre-defined tolerance is exceeded. Record measurer pseudonym, repeat number, date/session pseudonym, source, and protocol version in the controlled dataset.
5. Freeze the evaluation cases and analysis procedure before looking at results. Keep training/tuning cases separate from held-out evaluation cases. Report exclusions, missing pairs, sample counts, and per-measurement results.
6. If validating a camera method, compare its output to the pre-agreed reference protocol, measure each field separately, and record camera-estimate results separately from manual entry and tailor-verified data.
7. Have participants and qualified reviewers assess constructed-garment fit in a separate study. Do not use preview realism or measurement error as a substitute for fit outcomes.
8. Delete raw images and identifiable linkage according to the approved retention schedule. Do not store images or private measurement data in source control, test fixtures, logs, screenshots, or public issue trackers.

## Evidence status

The repository fixture is labelled **SYNTHETIC — NOT EVIDENCE OF REAL-WORLD ACCURACY** and exists only to test calculations. It contains no real participant measurements. No validated camera model or consented reference dataset is available. Camera measurement accuracy is **NOT VALIDATED**, and there is no real-world 98% result.

Preview realism, body-measurement accuracy, and physical garment-fit validation are separate evidence tracks; all are currently unvalidated against real study data.
