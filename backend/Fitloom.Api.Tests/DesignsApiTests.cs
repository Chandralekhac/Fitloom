using System.Net;
using System.Net.Http.Json;
using Fitloom.Api.Data;
using Fitloom.Api.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Fitloom.Api.Tests;

public sealed class DesignsApiTests
{
    [Fact]
    public async Task CreateDesign_ThenListAndRetrieve_ReturnsPersistedDesign()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/designs",
            new CreateDesignRequest { Description = "  A linen summer dress  " });

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Expected Created but received {(int)createResponse.StatusCode}: {await createResponse.Content.ReadAsStringAsync()}");
        Assert.NotNull(createResponse.Headers.Location);
        var created = await createResponse.Content.ReadFromJsonAsync<DesignResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("A linen summer dress", created.Description);
        Assert.Equal(DateTimeKind.Utc, created.CreatedAtUtc.Kind);

        var list = await client.GetFromJsonAsync<List<DesignResponse>>("/api/designs");
        Assert.NotNull(list);
        Assert.Contains(list, design => design.Id == created.Id);

        var retrieved = await client.GetFromJsonAsync<DesignResponse>(
            $"/api/designs/{created.Id}");
        Assert.Equal(created, retrieved);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("too long")]
    public async Task CreateDesign_InvalidDescription_ReturnsBadRequest(string description)
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var invalidDescription = description == "too long"
            ? new string('x', 2001)
            : description;

        var response = await client.PostAsJsonAsync(
            "/api/designs",
            new CreateDesignRequest { Description = invalidDescription });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.DoesNotContain("stack", await response.Content.ReadAsStringAsync());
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
