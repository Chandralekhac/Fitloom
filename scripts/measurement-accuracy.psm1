Set-StrictMode -Version Latest

$script:MeasurementKeys = @(
    'chest',
    'waist',
    'hips',
    'shoulder',
    'arm',
    'blouseLength',
    'skirtLength'
)
$script:ExpectedHeaders = @(
    'EvidenceLabel',
    'EvidenceLabelDisplay',
    'CaseId',
    'Measurement',
    'Source',
    'ReferenceCm',
    'MeasuredCm',
    'MeasurerId',
    'Replicate'
)
$script:AllowedSources = @('manual', 'camera_estimate', 'tailor_verified')
$script:SyntheticLabel = 'SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY'
$script:SyntheticLabelDisplay = 'SYNTHETIC ' + [char]0x2014 + ' NOT EVIDENCE OF REAL-WORLD ACCURACY'
$script:ConsentedLabel = 'CONSENTED_ANONYMISED_REFERENCE_DATA'
$script:ConsentedLabelDisplay = 'CONSENTED ANONYMISED REFERENCE DATA'

function Test-PositiveFiniteNumber {
    param([AllowNull()][object]$Value)

    if ($null -eq $Value -or [string]::IsNullOrWhiteSpace([string]$Value)) {
        return $false
    }

    $number = 0.0
    $parsed = [double]::TryParse(
        [string]$Value,
        [Globalization.NumberStyles]::Float,
        [Globalization.CultureInfo]::InvariantCulture,
        [ref]$number
    )

    return $parsed -and -not [double]::IsNaN($number) -and -not [double]::IsInfinity($number) -and $number -gt 0
}

function Import-MeasurementCsv {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Path)

    $lines = Get-Content -LiteralPath $Path -Encoding UTF8
    return @($lines | ConvertFrom-Csv)
}

function Get-MeasurementAccuracyReport {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)][object[]]$Rows,
        [Parameter(Mandatory)][ValidateSet('manual', 'camera_estimate', 'tailor_verified')][string]$Source,
        [Parameter(Mandatory)][ValidateSet('SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY', 'CONSENTED_ANONYMISED_REFERENCE_DATA')][string]$EvidenceLabel
    )

    if ($Rows.Count -eq 0) {
        throw 'The evaluation input contains no CSV rows.'
    }

    $headers = @($Rows[0].PSObject.Properties.Name)
    foreach ($header in $script:ExpectedHeaders) {
        if ($headers -notcontains $header) {
            throw "The evaluation CSV is missing required column '$header'."
        }
    }

    $buckets = @{}
    foreach ($key in $script:MeasurementKeys) {
        $buckets[$key] = @{
            Values = [System.Collections.Generic.List[double]]::new()
            Pairs = [System.Collections.Generic.List[object]]::new()
            InvalidCount = 0
        }
    }

    foreach ($row in $Rows) {
        $measurement = [string]$row.Measurement
        if (-not $buckets.ContainsKey($measurement)) {
            throw "Unknown measurement key '$measurement'."
        }
        $expectedDisplayLabel = if ($EvidenceLabel -eq $script:SyntheticLabel) {
            $script:SyntheticLabelDisplay
        } else {
            $script:ConsentedLabelDisplay
        }
        if ([string]$row.EvidenceLabel -cne $EvidenceLabel -or [string]$row.EvidenceLabelDisplay -cne $expectedDisplayLabel) {
            throw 'Evidence labels do not match the selected evaluation label; keep synthetic and real data separate.'
        }
        if ($script:AllowedSources -notcontains [string]$row.Source) {
            throw "Unknown source '$($row.Source)'."
        }
        if ([string]$row.Source -cne $Source) {
            continue
        }

        $bucket = $buckets[$measurement]
        $valid = -not [string]::IsNullOrWhiteSpace([string]$row.CaseId) `
            -and -not [string]::IsNullOrWhiteSpace([string]$row.MeasurerId) `
            -and -not [string]::IsNullOrWhiteSpace([string]$row.Replicate) `
            -and (Test-PositiveFiniteNumber $row.ReferenceCm) `
            -and (Test-PositiveFiniteNumber $row.MeasuredCm)
        if (-not $valid) {
            $bucket.InvalidCount++
            continue
        }

        $reference = [double]::Parse([string]$row.ReferenceCm, [Globalization.CultureInfo]::InvariantCulture)
        $measured = [double]::Parse([string]$row.MeasuredCm, [Globalization.CultureInfo]::InvariantCulture)
        $absoluteError = [Math]::Abs($measured - $reference)
        $apePercent = $absoluteError / $reference * 100
        $bucket.Values.Add($absoluteError)
        $bucket.Pairs.Add([pscustomobject]@{
            CaseId = [string]$row.CaseId
            MeasurerId = [string]$row.MeasurerId
            Measured = $measured
            ApePercent = $apePercent
        })
    }

    $results = [System.Collections.Generic.List[object]]::new()
    foreach ($key in $script:MeasurementKeys) {
        $bucket = $buckets[$key]
        $values = @($bucket.Values | Sort-Object)
        $count = $values.Count
        $validPairs = @($bucket.Pairs)
        $uniqueCaseCount = @($validPairs | ForEach-Object CaseId | Sort-Object -Unique).Count
        $passCount = @($validPairs | Where-Object { $_.ApePercent -le 2 }).Count
        $passRate = if ($count -gt 0) { $passCount / $count * 100 } else { $null }
        $mean = if ($count -gt 0) { ($values | Measure-Object -Average).Average } else { $null }
        $median = $null
        if ($count -gt 0) {
            $middle = [int][Math]::Floor($count / 2)
            $median = if ($count % 2 -eq 0) {
                ($values[$middle - 1] + $values[$middle]) / 2
            } else {
                $values[$middle]
            }
        }
        $p95 = if ($count -ge 20) {
            $rank = [int][Math]::Ceiling(0.95 * $count)
            $values[$rank - 1]
        } else {
            $null
        }

        $disagreementRanges = [System.Collections.Generic.List[double]]::new()
        foreach ($case in @($validPairs | Group-Object CaseId)) {
            $measurerMeans = @(
                $case.Group |
                    Group-Object MeasurerId |
                    ForEach-Object { ($_.Group | Measure-Object -Property Measured -Average).Average }
            )
            if ($measurerMeans.Count -ge 2) {
                $disagreementRanges.Add(
                    [double](($measurerMeans | Measure-Object -Maximum).Maximum - ($measurerMeans | Measure-Object -Minimum).Minimum)
                )
            }
        }

        $targetResult = if ($uniqueCaseCount -lt 30 -or $count -eq 0) {
            'NOT EVALUABLE'
        } elseif ($passRate -ge 98) {
            'PASS'
        } else {
            'FAIL'
        }
        $warnings = [System.Collections.Generic.List[string]]::new()
        if ($uniqueCaseCount -lt 30) {
            $warnings.Add('Fewer than 30 distinct cases; target not evaluable.')
        }
        if ($count -lt 20) {
            $warnings.Add('Fewer than 20 valid pairs; 95th percentile not reported.')
        }
        if ($count -eq 0) {
            $warnings.Add('No valid pairs for this measurement and source.')
        }

        $results.Add([pscustomobject]@{
            Measurement = $key
            Source = $Source
            ValidPairs = $count
            InvalidOrMissingPairs = $bucket.InvalidCount
            DistinctCases = $uniqueCaseCount
            MeanAbsoluteErrorCm = if ($null -ne $mean) { [Math]::Round($mean, 4) } else { $null }
            MedianAbsoluteErrorCm = if ($null -ne $median) { [Math]::Round($median, 4) } else { $null }
            P95AbsoluteErrorCm = if ($null -ne $p95) { [Math]::Round($p95, 4) } else { $null }
            PassRateAtOrBelow2Percent = if ($null -ne $passRate) { [Math]::Round($passRate, 2) } else { $null }
            TargetResult = $targetResult
            MultiMeasurerCaseGroups = $disagreementRanges.Count
            MeanBetweenMeasurerRangeCm = if ($disagreementRanges.Count -gt 0) {
                [Math]::Round(($disagreementRanges | Measure-Object -Average).Average, 4)
            } else {
                $null
            }
            Warning = $warnings -join ' '
        })
    }

    return $results.ToArray()
}

Export-ModuleMember -Function Get-MeasurementAccuracyReport, Import-MeasurementCsv
