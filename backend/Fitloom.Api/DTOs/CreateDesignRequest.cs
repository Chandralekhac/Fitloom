using System.ComponentModel.DataAnnotations;

namespace Fitloom.Api.DTOs;

public sealed class CreateDesignRequest
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    [RegularExpression(@"[\s\S]*\S[\s\S]*", ErrorMessage = "Description cannot contain only whitespace.")]
    public required string Description { get; init; }
}
