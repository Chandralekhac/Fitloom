namespace Fitloom.Api.Models;

public sealed class CaptureSession
{
    public Guid Id { get; set; }

    public Guid ProfileId { get; set; }

    public required string CaptureMode { get; set; }

    public required string ProtocolVersion { get; set; }

    public required string CalibrationMethod { get; set; }

    public required string ReadinessStatus { get; set; }

    public string AssessmentSource { get; set; } = "client-heuristic";

    public string? AssessmentModelVersion { get; set; }

    public string ProcessingStatus { get; set; } = "not-started";

    public string? ProcessingErrorCode { get; set; }

    public DateTime? ProcessedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<CaptureSessionView> Views { get; set; } = [];
}
