namespace Fitloom.Api.Models;

public sealed class CatalogProductImage
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public required string ObjectKey { get; set; }

    public required string AltText { get; set; }

    public int DisplayOrder { get; set; }

    public CatalogProduct Product { get; set; } = null!;
}
