namespace Fitloom.Api.DTOs;

public sealed record MeasurementProfileResponse(
    Guid ProfileId,
    string Unit,
    string Source,
    MeasurementValuesResponse Values,
    MeasurementCaptureContextResponse? CaptureContext,
    DateTime UpdatedAt,
    Guid? CaptureSessionId = null,
    IReadOnlyList<MeasurementProvenanceResponse>? MeasurementProvenance = null,
    IReadOnlyDictionary<string, MeasurementValueResponse>? Measurements = null);

public sealed record MeasurementValueResponse(decimal Value, string Unit);

public sealed record MeasurementProvenanceResponse(
    string MeasurementKey,
    string Source,
    Guid? CaptureSessionId,
    string? ModelVersion,
    decimal? Confidence,
    string VerificationStatus,
    DateTime RecordedAtUtc);

public sealed record MeasurementCaptureContextResponse(
    decimal HeightCm,
    decimal WeightKg);

public sealed record MeasurementValuesResponse(
    decimal Chest,
    decimal Waist,
    decimal Hips,
    decimal Shoulder,
    decimal Arm,
    decimal BlouseLength,
    decimal SkirtLength);
