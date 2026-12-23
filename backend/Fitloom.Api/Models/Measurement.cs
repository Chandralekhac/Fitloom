namespace Fitloom.Api.Models;

public sealed class Measurement
{
    public Guid Id { get; set; }

    public Guid ProfileId { get; set; }

    public required string MeasurementKey { get; set; }

    public decimal Value { get; set; }

    public required string Unit { get; set; }

    public required string Source { get; set; }

    public Guid? CaptureSessionId { get; set; }

    public string? ModelVersion { get; set; }

    public decimal? Confidence { get; set; }

    public required string VerificationStatus { get; set; }

    public DateTime RecordedAt { get; set; }
}