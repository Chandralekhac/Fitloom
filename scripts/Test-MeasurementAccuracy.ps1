$ErrorActionPreference = 'Stop'
$modulePath = Join-Path $PSScriptRoot 'measurement-accuracy.psm1'
$fixturePath = Join-Path $PSScriptRoot '..\docs\fixtures\measurement-accuracy-synthetic.csv'
Import-Module $modulePath -Force
$label = 'SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY'
$rows = @(Import-MeasurementCsv -Path $fixturePath)
$report = @(Get-MeasurementAccuracyReport -Rows $rows -Source 'manual' -EvidenceLabel $label)
$chest = $report | Where-Object Measurement -eq 'chest'
$waist = $report | Where-Object Measurement -eq 'waist'

if ($report.Count -ne 7) {
    throw "Expected seven measurement summaries; received $($report.Count)."
}
if ($chest.ValidPairs -ne 3 -or $chest.InvalidOrMissingPairs -ne 0) {
    throw 'Chest valid/invalid pair counts do not match the synthetic fixture.'
}
if ([Math]::Abs($chest.MeanAbsoluteErrorCm - 2.3333) -gt 0.0001) {
    throw 'Chest mean absolute error does not match the synthetic fixture.'
}
if ([Math]::Abs($chest.MedianAbsoluteErrorCm - 2) -gt 0.0001) {
    throw 'Chest median absolute error does not match the synthetic fixture.'
}
if ($chest.MultiMeasurerCaseGroups -ne 1 -or [Math]::Abs($chest.MeanBetweenMeasurerRangeCm - 2) -gt 0.0001) {
    throw 'Repeated-measurer disagreement does not match the synthetic fixture.'
}
if ($waist.InvalidOrMissingPairs -ne 2 -or $waist.ValidPairs -ne 2) {
    throw 'Waist missing-pair count does not match the synthetic fixture.'
}
if (@($report | Where-Object TargetResult -ne 'NOT EVALUABLE').Count -ne 0) {
    throw 'The small synthetic sample must not be reported as evaluable.'
}
if ($null -ne $chest.P95AbsoluteErrorCm) {
    throw 'The 95th percentile must not be reported for fewer than 20 valid pairs.'
}

$targetRows = [System.Collections.Generic.List[object]]::new()
for ($index = 1; $index -le 30; $index++) {
    $targetRows.Add([pscustomobject]@{
        EvidenceLabel = $label
        EvidenceLabelDisplay = 'SYNTHETIC ' + [char]0x2014 + ' NOT EVIDENCE OF REAL-WORLD ACCURACY'
        CaseId = "case-$index"
        Measurement = 'chest'
        Source = 'manual'
        ReferenceCm = '100'
        MeasuredCm = '100'
        MeasurerId = 'measurer-a'
        Replicate = '1'
    })
}
$passing = @(Get-MeasurementAccuracyReport -Rows $targetRows.ToArray() -Source 'manual' -EvidenceLabel $label) |
    Where-Object Measurement -eq 'chest'
if ($passing.TargetResult -ne 'PASS' -or $passing.PassRateAtOrBelow2Percent -ne 100) {
    throw 'A 30-case 100% synthetic pass fixture should meet the descriptive target.'
}
if ($passing.P95AbsoluteErrorCm -ne 0) {
    throw 'The 95th percentile should be reported for at least 20 valid pairs.'
}

for ($index = 1; $index -le 2; $index++) {
    $targetRows[$index - 1].MeasuredCm = '103'
}
$failing = @(Get-MeasurementAccuracyReport -Rows $targetRows.ToArray() -Source 'manual' -EvidenceLabel $label) |
    Where-Object Measurement -eq 'chest'
if ($failing.TargetResult -ne 'FAIL' -or $failing.PassRateAtOrBelow2Percent -ne 93.33) {
    throw 'A 30-case synthetic fixture below 98% should fail the descriptive target.'
}
if ($failing.P95AbsoluteErrorCm -ne 3) {
    throw 'The 95th percentile value does not match the 30-case synthetic fixture.'
}

$cameraReport = @(Get-MeasurementAccuracyReport -Rows $rows -Source 'camera_estimate' -EvidenceLabel $label)
if (@($cameraReport | Where-Object ValidPairs -ne 0).Count -ne 0) {
    throw 'The evaluator mixed manual and camera-estimate observations.'
}

$syntheticLabelDisplay = 'SYNTHETIC ' + [char]0x2014 + ' NOT EVIDENCE OF REAL-WORLD ACCURACY'
Write-Output "Synthetic accuracy evaluator tests passed. $syntheticLabelDisplay."
