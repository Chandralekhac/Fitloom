using Fitloom.Api.Configuration;
using Fitloom.Api.Data;
using Fitloom.Api.DTOs;
using Fitloom.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fitloom.Api.Services;

public sealed class ProductCatalogService(
    FitloomDbContext dbContext,
    IOptions<ProductImageOptions> imageOptions) : IProductCatalogService
{
    public async Task<IReadOnlyList<CatalogProductResponse>> GetProductsAsync(
        string? category,
        CancellationToken cancellationToken)
    {
        var query = dbContext.CatalogProducts
            .AsNoTracking()
            .Where(product => product.IsActive);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim().ToLower();
            query = query.Where(product => product.Category.ToLower() == normalizedCategory);
        }

        var products = await query
            .OrderBy(product => product.Name)
            .Include(product => product.Images)
            .Include(product => product.Variants)
            .ToListAsync(cancellationToken);

        return products.Select(MapProduct).ToArray();
    }

    private CatalogProductResponse MapProduct(CatalogProduct product) =>
        new(
            product.Id,
            product.Slug,
            product.Name,
            product.Category,
            product.Description,
            product.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => new CatalogProductImageResponse(
                    BuildImageUrl(image.ObjectKey),
                    image.AltText,
                    image.DisplayOrder))
                .ToArray(),
            product.Variants
                .Where(variant => variant.IsActive)
                .OrderBy(variant => variant.Size)
                .Select(variant => new CatalogProductVariantResponse(
                    variant.Id,
                    variant.Size,
                    variant.Price,
                    variant.Currency,
                    variant.StockQuantity > 0))
                .ToArray());

    private string BuildImageUrl(string objectKey)
    {
        var baseUrl = imageOptions.Value.PublicBaseUrl?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl)
            || !Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri)
            || (baseUri.Scheme != Uri.UriSchemeHttps && baseUri.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidOperationException(
                $"Configure '{ProductImageOptions.SectionName}:PublicBaseUrl' with the public CloudFront image base URL.");
        }

        var segments = objectKey.Split('/');
        if (segments.Length == 0
            || segments.Any(segment => string.IsNullOrWhiteSpace(segment) || segment is "." or "..")
            || objectKey.Contains('\\'))
        {
            throw new InvalidOperationException("Product image object keys must be relative S3 keys without empty or traversal segments.");
        }

        var escapedKey = string.Join(
            '/',
            segments.Select(Uri.EscapeDataString));
        var publicPath = baseUri.GetLeftPart(UriPartial.Path).TrimEnd('/');
        return $"{publicPath}/{escapedKey}";
    }
}
