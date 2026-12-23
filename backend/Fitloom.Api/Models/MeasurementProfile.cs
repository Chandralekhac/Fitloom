namespace Fitloom.Api.Models;

public sealed class MeasurementProfile
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public required string AccessTokenHash { get; set; }

    public required string Name { get; set; }

    public required string Unit { get; set; }

    public required string Source { get; set; }

    public required string ConsentVersion { get; set; }

    public DateTime ConsentAcceptedAtUtc { get; set; }

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
