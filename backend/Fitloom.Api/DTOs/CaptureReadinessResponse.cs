namespace Fitloom.Api.DTOs;

public sealed record CaptureReadinessResponse(
    bool IsComplete,
    bool AllowsAutomaticMeasurement,
    string Status,
    IReadOnlyList<string> MissingViews,
    IReadOnlyList<string> RetakeViews,
    string Message);
