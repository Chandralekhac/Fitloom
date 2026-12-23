namespace Fitloom.Api.DTOs;

public sealed record MeasurementHistoryResponse(
    Guid ProfileId,
    string MeasurementKey,
    IReadOnlyList<MeasurementHistoryEntryResponse> History);

public sealed record MeasurementHistoryEntryResponse(
    Guid CorrectionId,
    decimal OriginalValue,
    decimal CorrectedValue,
    string Unit,
    string Source,
    DateTime RecordedAtUtc);

public sealed class UpdateMeasurementRequest
{
    public decimal Value { get; init; }

    public string Unit { get; init; } = "cm";

    public string CorrectionNote { get; init; } = string.Empty;
}
