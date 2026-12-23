[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$InputPath,
    [ValidateSet('manual', 'camera_estimate', 'tailor_verified')][string]$Source = 'manual',
    [ValidateSet('SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY', 'CONSENTED_ANONYMISED_REFERENCE_DATA')][string]$EvidenceLabel = 'SYNTHETIC_NOT_EVIDENCE_OF_REAL_WORLD_ACCURACY'
)

$ErrorActionPreference = 'Stop'
$modulePath = Join-Path $PSScriptRoot 'measurement-accuracy.psm1'
Import-Module $modulePath -Force
$resolvedPath = Resolve-Path -LiteralPath $InputPath
$rows = @(Import-MeasurementCsv -Path $resolvedPath)
$report = Get-MeasurementAccuracyReport -Rows $rows -Source $Source -EvidenceLabel $EvidenceLabel
$report | Format-List
