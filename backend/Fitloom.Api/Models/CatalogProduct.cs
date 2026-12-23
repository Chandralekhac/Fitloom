namespace Fitloom.Api.Models;

public sealed class CatalogProduct
{
    public Guid Id { get; set; }

    public required string Slug { get; set; }

    public required string Name { get; set; }

    public required string Category { get; set; }

    public required string Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public List<CatalogProductImage> Images { get; set; } = [];

    public List<CatalogProductVariant> Variants { get; set; } = [];
}
