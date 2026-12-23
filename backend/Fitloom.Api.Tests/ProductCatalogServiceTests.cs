using Fitloom.Api.Configuration;
using Fitloom.Api.Data;
using Fitloom.Api.Models;
using Fitloom.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fitloom.Api.Tests;

public sealed class ProductCatalogServiceTests
{
    [Fact]
    public async Task GetProductsAsync_EmptyCatalog_ReturnsEmptyListWithoutImageConfiguration()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateService(dbContext);

        var products = await service.GetProductsAsync(null, CancellationToken.None);

        Assert.Empty(products);
    }

    [Fact]
    public async Task GetProductsAsync_CategoryFilter_IsTrimmedCaseInsensitiveAndExcludesInactiveProducts()
    {
        await using var dbContext = CreateDbContext();
        dbContext.CatalogProducts.AddRange(
            CreateProduct("standard-fit", "Standard Fit", isActive: true),
            CreateProduct("lehenga", "Lehenga", isActive: true),
            CreateProduct("inactive", "Standard Fit", isActive: false));
        await dbContext.SaveChangesAsync();
        var service = CreateService(dbContext);

        var products = await service.GetProductsAsync("  sTaNdArD fIt  ", CancellationToken.None);

        var product = Assert.Single(products);
        Assert.Equal("standard-fit", product.Slug);
    }

    [Fact]
    public async Task GetProductsAsync_MapsImagesInDisplayOrderAndOnlyActiveVariants()
    {
        await using var dbContext = CreateDbContext();
        var product = CreateProduct("green-set", "Green Set", isActive: true);
        product.Images.Add(new CatalogProductImage
        {
            ObjectKey = "products/green outfit/main image#.jpg",
            AltText = "Green outfit",
            DisplayOrder = 2
        });
        product.Images.Add(new CatalogProductImage
        {
            ObjectKey = "products/green-outfit/thumbnail.jpg",
            AltText = "Green outfit thumbnail",
            DisplayOrder = 1
        });
        product.Variants.Add(new CatalogProductVariant
        {
            Sku = "GREEN-M",
            Size = "M",
            Price = 125.50m,
            Currency = "USD",
            StockQuantity = 3,
            IsActive = true
        });
        product.Variants.Add(new CatalogProductVariant
        {
            Sku = "GREEN-L",
            Size = "L",
            Price = 125.50m,
            Currency = "USD",
            StockQuantity = 0,
            IsActive = true
        });
        product.Variants.Add(new CatalogProductVariant
        {
            Sku = "GREEN-XL",
            Size = "XL",
            Price = 125.50m,
            Currency = "USD",
            StockQuantity = 10,
            IsActive = false
        });
        dbContext.CatalogProducts.Add(product);
        await dbContext.SaveChangesAsync();
        var service = CreateService(dbContext, "https://cdn.example.test/catalog/");

        var result = Assert.Single(await service.GetProductsAsync(null, CancellationToken.None));

        Assert.Equal(
            new[] { 1, 2 },
            result.Images.Select(image => image.DisplayOrder));
        Assert.Equal(
            new[]
            {
                "https://cdn.example.test/catalog/products/green-outfit/thumbnail.jpg",
                "https://cdn.example.test/catalog/products/green%20outfit/main%20image%23.jpg"
            },
            result.Images.Select(image => image.Url));
        Assert.Collection(
            result.Variants,
            variant =>
            {
                Assert.Equal("L", variant.Size);
                Assert.False(variant.IsAvailable);
            },
            variant =>
            {
                Assert.Equal("M", variant.Size);
                Assert.True(variant.IsAvailable);
            });
    }

    [Fact]
    public async Task GetProductsAsync_ImageWithoutPublicBaseUrl_ThrowsConfigurationError()
    {
        await using var dbContext = CreateDbContext();
        var product = CreateProduct("green-set", "Green Set", isActive: true);
        product.Images.Add(new CatalogProductImage
        {
            ObjectKey = "products/green-set/main.jpg",
            AltText = "Green outfit",
            DisplayOrder = 1
        });
        dbContext.CatalogProducts.Add(product);
        await dbContext.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(dbContext).GetProductsAsync(null, CancellationToken.None));

        Assert.Contains("ProductImages:PublicBaseUrl", error.Message);
    }

    [Theory]
    [InlineData("ftp://images.example.test")]
    [InlineData("not a URL")]
    public async Task GetProductsAsync_InvalidPublicBaseUrl_ThrowsConfigurationError(string baseUrl)
    {
        await using var dbContext = CreateDbContext();
        var product = CreateProduct("green-set", "Green Set", isActive: true);
        product.Images.Add(new CatalogProductImage
        {
            ObjectKey = "products/green-set/main.jpg",
            AltText = "Green outfit",
            DisplayOrder = 1
        });
        dbContext.CatalogProducts.Add(product);
        await dbContext.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(dbContext, baseUrl).GetProductsAsync(null, CancellationToken.None));
    }

    [Fact]
    public async Task GetProductsAsync_TraversalObjectKey_ThrowsInvalidOperation()
    {
        await using var dbContext = CreateDbContext();
        var product = CreateProduct("green-set", "Green Set", isActive: true);
        product.Images.Add(new CatalogProductImage
        {
            ObjectKey = "products/../private.jpg",
            AltText = "Green outfit",
            DisplayOrder = 1
        });
        dbContext.CatalogProducts.Add(product);
        await dbContext.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(dbContext, "https://cdn.example.test")
                .GetProductsAsync(null, CancellationToken.None));
    }

    private static FitloomDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<FitloomDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new FitloomDbContext(options);
    }

    private static ProductCatalogService CreateService(
        FitloomDbContext dbContext,
        string? publicBaseUrl = null) =>
        new(dbContext, Options.Create(new ProductImageOptions { PublicBaseUrl = publicBaseUrl }));

    private static CatalogProduct CreateProduct(string slug, string category, bool isActive) =>
        new()
        {
            Slug = slug,
            Name = slug,
            Category = category,
            Description = "A test catalogue item",
            IsActive = isActive,
            CreatedAtUtc = DateTime.UtcNow
        };
}
