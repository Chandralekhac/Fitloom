namespace Fitloom.Api.DTOs;

public sealed class MeasurementCalculationRequest
{
    public Guid? CaptureSessionId { get; init; }

    public IReadOnlyDictionary<string, object>? ReconstructionData { get; init; }

    public string Unit { get; init; } = "cm";
}

public sealed record MeasurementCalculationResponse(
    string Status,
    bool AllowsAutomaticMeasurement,
    IReadOnlyList<string> MeasurementsAvailable,
    IReadOnlyList<string> Warnings,
    string Message);
