namespace Fitloom.Api.Models;

public sealed class MeasurementCorrection
{
    public Guid Id { get; set; }

    public Guid ProfileId { get; set; }

    public Guid MeasurementId { get; set; }

    public required string MeasurementKey { get; set; }

    public decimal OriginalValue { get; set; }

    public decimal CorrectedValue { get; set; }

    public required string Unit { get; set; }

    public required string Source { get; set; }

    public DateTime RecordedAtUtc { get; set; }
}
