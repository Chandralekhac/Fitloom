namespace Fitloom.Api.Models;

public sealed class CatalogProductVariant
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public required string Sku { get; set; }

    public required string Size { get; set; }

    public decimal Price { get; set; }

    public required string Currency { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }

    public CatalogProduct Product { get; set; } = null!;
}
