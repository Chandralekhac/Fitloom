namespace Fitloom.Api.Models;

public sealed class User
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public string? DisplayName { get; set; }

    public string? Phone { get; set; }

    public string? AuthProvider { get; set; }

    public string? AuthSubject { get; set; }

    public required string Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
