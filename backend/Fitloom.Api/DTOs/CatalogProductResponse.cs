namespace Fitloom.Api.DTOs;

public sealed record CatalogProductResponse(
    Guid Id,
    string Slug,
    string Name,
    string Category,
    string Description,
    IReadOnlyList<CatalogProductImageResponse> Images,
    IReadOnlyList<CatalogProductVariantResponse> Variants);

public sealed record CatalogProductImageResponse(
    string Url,
    string AltText,
    int DisplayOrder);

public sealed record CatalogProductVariantResponse(
    Guid Id,
    string Size,
    decimal Price,
    string Currency,
    bool IsAvailable);
