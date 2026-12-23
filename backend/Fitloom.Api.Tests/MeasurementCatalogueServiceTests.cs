using Fitloom.Api.Configuration;
using Fitloom.Api.Services;
using Microsoft.Extensions.Options;

namespace Fitloom.Api.Tests;

public sealed class MeasurementCatalogueServiceTests
{
    [Fact]
    public void Catalogue_AcceptsNewDressCategoriesThroughConfiguration()
    {
        var catalogueOptions = new MeasurementCatalogueOptions
        {
            Version = "test-v1",
            Measurements =
            [
                new MeasurementDefinitionOptions
                {
                    Key = "bodyLength",
                    DisplayName = "Body length",
                    Domain = "body",
                    Kind = "linear",
                    Unit = "cm",
                    Availability = "manual-supported",
                    MinimumPlausibleValue = 20,
                    MaximumPlausibleValue = 200,
                    Guidance = "Define landmarks before enabling collection.",
                },
            ],
            Categories =
            [
                new GarmentCategoryOptions
                {
                    Key = "future-occasion-dress",
                    DisplayName = "Future occasion dress",
                    RequirementStatus = "configurable-domain-review-required",
                    RequiredMeasurements = ["bodyLength"],
                },
            ],
        };
        var service = new MeasurementCatalogueService(Options.Create(catalogueOptions));

        var response = service.GetCatalogue();

        Assert.Equal("test-v1", response.Version);
        var category = Assert.Single(response.Garments);
        Assert.Equal("future-occasion-dress", category.GarmentKey);
        Assert.Equal("bodyLength", Assert.Single(category.RequiredMeasurements));
        Assert.Empty(service.ValidateManualMeasurements(
            new Dictionary<string, decimal> { ["bodyLength"] = 100 }));
        Assert.Contains(
            "additionalMeasurements.bodyLength",
            service.ValidateManualMeasurements(
                new Dictionary<string, decimal> { ["bodyLength"] = 250 }).Keys);
    }
}
