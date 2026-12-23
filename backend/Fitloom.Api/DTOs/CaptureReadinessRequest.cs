using System.ComponentModel.DataAnnotations;

namespace Fitloom.Api.DTOs;

public sealed class CaptureReadinessRequest : IValidatableObject
{
    [Required]
    [MaxLength(80)]
    public required string ProtocolVersion { get; init; }

    [Required]
    [RegularExpression("^(none|fiducial|known-reference|calibrated-camera|depth-sensor)$")]
    public required string CalibrationMethod { get; init; }

    [Required]
    [MaxLength(4)]
    public required IReadOnlyList<CaptureViewRequest> Views { get; init; }

    [Required]
    [RegularExpression("^(four-view|guided-rotation-video)$")]
    public string CaptureMode { get; init; } = "four-view";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Views is null)
        {
            yield return new ValidationResult(
                "Capture views are required.",
                [nameof(Views)]);
            yield break;
        }

        var duplicateView = Views
            .GroupBy(view => view.View)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicateView is not null)
        {
            yield return new ValidationResult(
                "Each capture view may appear only once.",
                [nameof(Views)]);
        }
    }
}

public sealed class CaptureViewRequest
{
    [Required]
    [RegularExpression("^(front|left|back|right)$")]
    public required string View { get; init; }

    [Required]
    [RegularExpression("^(not-checked|full-body-ready|uncertain|insufficient)$")]
    public required string FramingStatus { get; init; }

    [Required]
    [RegularExpression("^(not-checked|stable|unstable|low-confidence)$")]
    public required string StabilityStatus { get; init; }

    [Range(0, 1)]
    public decimal? Confidence { get; init; }

    [Range(0, 1)]
    public decimal? LightingQuality { get; init; }

    [Range(0, 1)]
    public decimal? BlurQuality { get; init; }
}
