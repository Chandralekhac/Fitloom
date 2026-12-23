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

public sealed class MeasurementCalculationAndCorrectionTests
{
    [Fact]
    public async Task MeasurementCalculation_AlwaysAbstainsUntilValidatedProviderExists()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/measurement-calculation",
            new MeasurementCalculationRequest
            {
                CaptureSessionId = Guid.NewGuid(),
                ReconstructionData = new Dictionary<string, object>
                {
                    ["mesh"] = "not-a-real-reconstruction",
                },
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<MeasurementCalculationResponse>();
        Assert.NotNull(result);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("not-ready", result.Status);
        Assert.Empty(result.MeasurementsAvailable);
    }

    [Fact]
    public async Task ManualCorrection_ConvertsUnitsAndRecordsHistory()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var profileId = Guid.NewGuid();
        const string token = "test-measurement-access-token-with-enough-entropy";
        client.DefaultRequestHeaders.Add("X-Measurement-Access-Token", token);

        var saveResponse = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            new SaveMeasurementProfileRequest
            {
                ParticipantIsAdult = true,
                ConsentAccepted = true,
                Source = "manual",
                Values = new MeasurementValuesRequest
                {
                    Chest = 92,
                    Waist = 74,
                    Hips = 100,
                    Shoulder = 40,
                    Arm = 58,
                    BlouseLength = 38,
                    SkirtLength = 100,
                },
            });
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var patchResponse = await client.PatchAsJsonAsync(
            $"/api/measurement-profiles/{profileId}/measurements/waist",
            new UpdateMeasurementRequest
            {
                Value = 30,
                Unit = "in",
            });
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        var saved = await patchResponse.Content.ReadFromJsonAsync<MeasurementProfileResponse>();
        Assert.NotNull(saved);
        Assert.Equal(76.2m, saved.Values.Waist);

        var historyResponse = await client.GetAsync(
            $"/api/measurement-profiles/{profileId}/measurements/waist/history");
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<MeasurementHistoryResponse>();
        Assert.NotNull(history);
        var entry = Assert.Single(history.History);
        Assert.Equal(74m, entry.OriginalValue);
        Assert.Equal(76.2m, entry.CorrectedValue);
        Assert.Equal("manual-corrected", entry.Source);
    }
}

public sealed class FitloomApiFactory : WebApplicationFactory<Program>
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
