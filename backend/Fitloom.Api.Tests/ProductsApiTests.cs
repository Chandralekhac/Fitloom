using System.Net;
using System.Net.Http.Json;
using Fitloom.Api.Data;
using Fitloom.Api.DTOs;
using Fitloom.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Fitloom.Api.Tests;

public sealed class ProductsApiTests
{
    [Fact]
    public async Task GetProducts_CategoryQuery_ReturnsActiveMatchingProducts()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FitloomDbContext>();
            dbContext.CatalogProducts.AddRange(
                new CatalogProduct
                {
                    Slug = "standard-dress",
                    Name = "Standard Dress",
                    Category = "Standard Fit",
                    Description = "A sample product",
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new CatalogProduct
                {
                    Slug = "inactive-dress",
                    Name = "Inactive Dress",
                    Category = "Standard Fit",
                    Description = "An inactive sample product",
                    IsActive = false,
                    CreatedAtUtc = DateTime.UtcNow
                });
            await dbContext.SaveChangesAsync();
        }

        var response = await client.GetAsync("/api/products?category=%20standard%20fit%20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<CatalogProductResponse>>();
        var product = Assert.Single(products!);
        Assert.Equal("standard-dress", product.Slug);
    }

    private sealed class FitloomApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var databaseName = Guid.NewGuid().ToString();
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<FitloomDbContext>>();
                services.RemoveAll<DbContextOptions<FitloomDbContext>>();
                services.RemoveAll<FitloomDbContext>();
                services.AddDbContext<FitloomDbContext>(options =>
                    options.UseInMemoryDatabase(databaseName));
            });
        }
    }
}
