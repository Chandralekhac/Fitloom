using System.ComponentModel.DataAnnotations;

namespace Fitloom.Api.DTOs;

public sealed class SaveMeasurementProfileRequest : IValidatableObject
{
    public bool ParticipantIsAdult { get; init; }

    public bool ConsentAccepted { get; init; }

    [Required]
    [RegularExpression("^(manual|camera-assisted-manual)$")]
    public required string Source { get; init; }

    [Required]
    public required MeasurementValuesRequest Values { get; init; }

    public IReadOnlyDictionary<string, decimal> AdditionalMeasurements { get; init; }
        = new Dictionary<string, decimal>(StringComparer.Ordinal);

    public MeasurementCaptureContextRequest? CaptureContext { get; init; }

    public Guid? CaptureSessionId { get; init; }

    public CaptureReadinessRequest? CaptureSession { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!ParticipantIsAdult)
        {
            yield return new ValidationResult(
                "Measurement profiles can currently be saved only by an adult participant.",
                [nameof(ParticipantIsAdult)]);
        }

        if (!ConsentAccepted)
        {
            yield return new ValidationResult(
                "Explicit consent is required to save measurements.",
                [nameof(ConsentAccepted)]);
        }

        if (Source == "camera-assisted-manual" && CaptureContext is null)
        {
            yield return new ValidationResult(
                "Height and weight are required for a camera-assisted session.",
                [nameof(CaptureContext)]);
        }

        if (CaptureSessionId.HasValue && CaptureSession is not null)
        {
            yield return new ValidationResult(
                "Provide either a saved capture-session ID or new capture metadata, not both.",
                [nameof(CaptureSessionId), nameof(CaptureSession)]);
        }

        if (AdditionalMeasurements is null)
        {
            yield return new ValidationResult(
                "Additional measurements must be an object.",
                [nameof(AdditionalMeasurements)]);
            yield break;
        }

        if (AdditionalMeasurements.Count > 64)
        {
            yield return new ValidationResult(
                "At most 64 additional measurements may be saved at once.",
                [nameof(AdditionalMeasurements)]);
        }

        var legacyKeys = new HashSet<string>(
            ["chest", "waist", "hips", "shoulder", "arm", "blouseLength", "skirtLength", "heightCm", "weightKg"],
            StringComparer.Ordinal);
        foreach (var (key, value) in AdditionalMeasurements)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                yield return new ValidationResult(
                    "Additional measurement keys cannot be empty.",
                    [nameof(AdditionalMeasurements)]);
            }
            else if (legacyKeys.Contains(key))
            {
                yield return new ValidationResult(
                    $"'{key}' is already supplied by the standard measurement fields.",
                    [nameof(AdditionalMeasurements)]);
            }

            if (value <= 0)
            {
                yield return new ValidationResult(
                    $"Additional measurement '{key}' must be greater than zero.",
                    [nameof(AdditionalMeasurements)]);
            }
        }
    }
}

public sealed class MeasurementCaptureContextRequest
{
    [Range(typeof(decimal), "100", "240")]
    public decimal HeightCm { get; init; }

    [Range(typeof(decimal), "25", "300")]
    public decimal WeightKg { get; init; }
}

public sealed class MeasurementValuesRequest
{
    [Range(typeof(decimal), "40", "200")]
    public decimal Chest { get; init; }

    [Range(typeof(decimal), "30", "200")]
    public decimal Waist { get; init; }

    [Range(typeof(decimal), "40", "220")]
    public decimal Hips { get; init; }

    [Range(typeof(decimal), "20", "80")]
    public decimal Shoulder { get; init; }

    [Range(typeof(decimal), "10", "100")]
    public decimal Arm { get; init; }

    [Range(typeof(decimal), "20", "100")]
    public decimal BlouseLength { get; init; }

    [Range(typeof(decimal), "30", "180")]
    public decimal SkirtLength { get; init; }
}
