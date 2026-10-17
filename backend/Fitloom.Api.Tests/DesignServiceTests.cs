using Fitloom.Api.Data;
using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Fitloom.Api.Tests;

public sealed class DesignServiceTests
{
    [Fact]
    public async Task CreateAsync_TrimsAndPersistsDescriptionWithGeneratedId()
    {
        await using var dbContext = CreateDbContext();
        var service = new DesignService(dbContext);

        var design = await service.CreateAsync(
            "  A linen summer dress  ",
            CancellationToken.None);

        Assert.True(design.Id > 0);
        Assert.Equal("A linen summer dress", design.Description);
        Assert.Equal(DateTimeKind.Utc, design.CreatedAtUtc.Kind);

        var storedDesign = await service.GetByIdAsync(design.Id, CancellationToken.None);
        Assert.NotNull(storedDesign);
        Assert.Equal(design.Description, storedDesign.Description);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsDesignsNewestFirst()
    {
        await using var dbContext = CreateDbContext();
        var service = new DesignService(dbContext);
        var first = await service.CreateAsync("First design", CancellationToken.None);
        var second = await service.CreateAsync("Second design", CancellationToken.None);
        first.CreatedAtUtc = DateTime.UtcNow.AddMinutes(-1);
        second.CreatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        var designs = await service.GetAllAsync(CancellationToken.None);

        Assert.Equal(new[] { second.Id, first.Id }, designs.Select(design => design.Id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateDesignRequest_RejectsEmptyOrWhitespaceDescription(string description)
    {
        var request = new CreateDesignRequest { Description = description };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);

        Assert.False(isValid);
    }

    [Fact]
    public void CreateDesignRequest_RejectsDescriptionOverMaximumLength()
    {
        var request = new CreateDesignRequest { Description = new string('a', 2001) };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);

        Assert.False(isValid);
    }

    private static FitloomDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<FitloomDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new FitloomDbContext(options);
    }
}
