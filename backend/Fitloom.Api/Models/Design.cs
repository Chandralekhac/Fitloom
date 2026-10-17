namespace Fitloom.Api.Models;

public sealed class Design
{
    public int Id { get; set; }

    public required string Description { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
