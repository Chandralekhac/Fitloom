namespace Fitloom.Api.Models;

public sealed class CaptureSessionView
{
    public Guid CaptureSessionId { get; set; }

    public required string View { get; set; }

    public required string FramingStatus { get; set; }

    public required string StabilityStatus { get; set; }

    public decimal? Confidence { get; set; }

    public decimal? LightingQuality { get; set; }

    public decimal? BlurQuality { get; set; }
}
