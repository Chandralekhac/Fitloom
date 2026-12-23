using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public interface IProductCatalogService
{
    Task<IReadOnlyList<CatalogProductResponse>> GetProductsAsync(
        string? category,
        CancellationToken cancellationToken);
}
