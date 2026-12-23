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

public sealed class MeasurementProfilesApiTests
{
    [Fact]
    public async Task MeasurementCatalogue_ReturnsGarmentsAndHonestModelStatus()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/measurement-catalogue");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var catalogue = await response.Content.ReadFromJsonAsync<MeasurementCatalogueResponse>();
        Assert.NotNull(catalogue);
        Assert.Equal("1", catalogue.Version);
        Assert.Contains(catalogue.Measurements, measurement => measurement.Key == "chest");
        Assert.Contains(catalogue.Garments, garment => garment.GarmentKey == "lehenga-choli-skirt-set");
        Assert.Contains(catalogue.Garments, garment => garment.GarmentKey == "salwar-kameez");
        Assert.Contains(catalogue.Garments, garment => garment.GarmentKey == "western-dress");
        var measurementKeys = catalogue.Measurements.Select(measurement => measurement.Key).ToHashSet();
        Assert.All(catalogue.Garments.SelectMany(garment =>
                garment.RequiredMeasurements.Concat(garment.OptionalMeasurements)),
            key => Assert.Contains(key, measurementKeys));
        Assert.All(catalogue.ModelComponents, component =>
            Assert.False(component.AcceptsAutomaticOutput));
    }

    [Fact]
    public async Task CaptureReadiness_MissingCalibration_ReturnsUncalibrated()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "none",
                Views = new[] { "front", "left", "back", "right" }
                    .Select(view => new CaptureViewRequest
                    {
                        View = view,
                        FramingStatus = "full-body-ready",
                        StabilityStatus = "stable",
                        Confidence = 0.95m,
                        LightingQuality = 0.90m,
                        BlurQuality = 0.90m,
                    })
                    .ToArray(),
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CaptureReadinessResponse>();
        Assert.NotNull(result);
        Assert.False(result.IsComplete);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("uncalibrated", result.Status);
    }

    [Fact]
    public async Task CaptureReadiness_CalibratedCompleteCapture_AbstainsUntilModelIsReady()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var views = new[] { "front", "left", "back", "right" }.Select(view =>
            new CaptureViewRequest
            {
                View = view,
                FramingStatus = "full-body-ready",
                StabilityStatus = "stable",
                Confidence = 0.95m,
                LightingQuality = 0.90m,
                BlurQuality = 0.90m,
            }).ToArray();

        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "calibrated-camera",
                Views = views,
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CaptureReadinessResponse>();
        Assert.NotNull(result);
        Assert.True(result.IsComplete);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("complete-but-model-not-ready", result.Status);
    }

    [Fact]
    public async Task CaptureReadiness_IncompleteCapture_ReportsMissingViewsAndAbstains()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "calibrated-camera",
                Views = [CreateReadyView("front")],
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CaptureReadinessResponse>();
        Assert.NotNull(result);
        Assert.False(result.IsComplete);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("insufficient", result.Status);
        Assert.Equal(new[] { "left", "back", "right" }, result.MissingViews);
    }

    [Fact]
    public async Task CaptureReadiness_LowQualityView_RequestsRetakeAndAbstains()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "calibrated-camera",
                Views = new[] { "front", "left", "back", "right" }
                    .Select(view => CreateReadyView(view, view == "left" ? 0.60m : 0.95m))
                    .ToArray(),
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CaptureReadinessResponse>();
        Assert.NotNull(result);
        Assert.False(result.IsComplete);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("insufficient", result.Status);
        Assert.Equal(new[] { "left" }, result.RetakeViews);
    }

    [Fact]
    public async Task CaptureReadiness_UnsupportedRotationVideo_AbstainsExplicitly()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "none",
                CaptureMode = "guided-rotation-video",
                Views = [],
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CaptureReadinessResponse>();
        Assert.NotNull(result);
        Assert.False(result.IsComplete);
        Assert.False(result.AllowsAutomaticMeasurement);
        Assert.Equal("rotation-video-not-supported", result.Status);
    }

    [Theory]
    [InlineData("front")]
    [InlineData("diagonal")]
    public async Task CaptureReadiness_DuplicateOrUnknownView_IsRejected(string secondView)
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/capture-readiness",
            new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "calibrated-camera",
                Views = [CreateReadyView("front"), CreateReadyView(secondView)],
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveMeasurementProfile_ThenLoad_ReturnsPersistedValues()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var profileId = Guid.NewGuid();
        const string accessToken = "test-measurement-access-token-with-enough-entropy";
        client.DefaultRequestHeaders.Add("X-Measurement-Access-Token", accessToken);
        var request = new SaveMeasurementProfileRequest
        {
            Source = "camera-assisted-manual",
            ParticipantIsAdult = true,
            ConsentAccepted = true,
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
            AdditionalMeasurements = new Dictionary<string, decimal>
            {
                ["underbust"] = 82,
            },
            CaptureContext = new MeasurementCaptureContextRequest
            {
                HeightCm = 168,
                WeightKg = 62,
            },
            CaptureSession = new CaptureReadinessRequest
            {
                CaptureMode = "four-view",
                ProtocolVersion = "pose-guide-v1",
                CalibrationMethod = "none",
                Views = new[] { "front", "left", "back", "right" }
                    .Select(view => new CaptureViewRequest
                    {
                        View = view,
                        FramingStatus = "full-body-ready",
                        StabilityStatus = "stable",
                    })
                    .ToArray(),
            },
        };

        var saveResponse = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            request);

        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);
        var saved = await saveResponse.Content.ReadFromJsonAsync<MeasurementProfileResponse>();
        Assert.NotNull(saved);
        Assert.Equal(profileId, saved.ProfileId);
        Assert.Equal("cm", saved.Unit);
        Assert.Equal("camera-assisted-manual", saved.Source);
        Assert.Equal(92, saved.Values.Chest);
        Assert.Equal(168, saved.CaptureContext?.HeightCm);
        Assert.Equal(62, saved.CaptureContext?.WeightKg);
        Assert.Equal(82, saved.Measurements!["underbust"].Value);
        Assert.Equal("cm", saved.Measurements["underbust"].Unit);
        Assert.NotNull(saved.CaptureSessionId);
        var chestProvenance = Assert.Single(
            saved.MeasurementProvenance!,
            item => item.MeasurementKey == "chest");
        Assert.Equal("camera-assisted-manual", chestProvenance.Source);
        Assert.Equal(saved.CaptureSessionId, chestProvenance.CaptureSessionId);
        Assert.Null(chestProvenance.ModelVersion);
        Assert.Null(chestProvenance.Confidence);
        Assert.Equal("unverified", chestProvenance.VerificationStatus);

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FitloomDbContext>();
            var weight = await dbContext.Measurements.SingleAsync(
                measurement => measurement.ProfileId == profileId
                    && measurement.MeasurementKey == "weightKg");
            Assert.Equal("kg", weight.Unit);
            Assert.Equal("camera-assisted-manual", weight.Source);
            Assert.Equal(saved.CaptureSessionId, weight.CaptureSessionId);
            var underbust = await dbContext.Measurements.SingleAsync(
                measurement => measurement.ProfileId == profileId
                    && measurement.MeasurementKey == "underbust");
            Assert.Equal(82, underbust.Value);
            Assert.Equal("cm", underbust.Unit);
            Assert.Equal("unverified", underbust.VerificationStatus);
            Assert.Equal(saved.CaptureSessionId, underbust.CaptureSessionId);
            var session = await dbContext.CaptureSessions
                .Include(captureSession => captureSession.Views)
                .SingleAsync(captureSession => captureSession.Id == saved.CaptureSessionId);
            Assert.Equal("uncalibrated", session.ReadinessStatus);
            Assert.Equal("four-view", session.CaptureMode);
            Assert.Equal(4, session.Views.Count);
            Assert.Null(session.AssessmentModelVersion);
        }

        var loaded = await client.GetFromJsonAsync<MeasurementProfileResponse>(
            $"/api/measurement-profiles/{profileId}");

        Assert.NotNull(loaded);
        Assert.Equal(saved.ProfileId, loaded.ProfileId);
        Assert.Equal(saved.Unit, loaded.Unit);
        Assert.Equal(saved.Source, loaded.Source);
        Assert.Equal(saved.Values, loaded.Values);
        Assert.Equal(saved.CaptureContext, loaded.CaptureContext);
        Assert.Equal(saved.CaptureSessionId, loaded.CaptureSessionId);
        Assert.Equal(saved.UpdatedAt, loaded.UpdatedAt);
        Assert.Equal(saved.Measurements!.Count, loaded.Measurements!.Count);
        foreach (var (key, savedMeasurement) in saved.Measurements)
        {
            Assert.Equal(savedMeasurement, loaded.Measurements[key]);
        }
        Assert.Equal(saved.MeasurementProvenance!.Count, loaded.MeasurementProvenance!.Count);
        foreach (var savedMeasurement in saved.MeasurementProvenance)
        {
            var loadedMeasurement = Assert.Single(
                loaded.MeasurementProvenance,
                item => item.MeasurementKey == savedMeasurement.MeasurementKey);
            Assert.Equal(savedMeasurement, loadedMeasurement);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FitloomDbContext>();
            var chest = await dbContext.Measurements.SingleAsync(
                measurement => measurement.ProfileId == profileId
                    && measurement.MeasurementKey == "chest");
            chest.ModelVersion = "measurement-model-v1";
            chest.Confidence = 0.98m;
            chest.VerificationStatus = "verified";
            await dbContext.SaveChangesAsync();
        }

        var updated = await client.GetFromJsonAsync<MeasurementProfileResponse>(
            $"/api/measurement-profiles/{profileId}");
        Assert.NotNull(updated);
        var updatedChest = Assert.Single(
            updated.MeasurementProvenance!,
            item => item.MeasurementKey == "chest");
        Assert.Equal("camera-assisted-manual", updatedChest.Source);
        Assert.Equal(saved.CaptureSessionId, updatedChest.CaptureSessionId);
        Assert.Equal("measurement-model-v1", updatedChest.ModelVersion);
        Assert.Equal(0.98m, updatedChest.Confidence);
        Assert.Equal("verified", updatedChest.VerificationStatus);

        var legacyResaveResponse = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            CreateManualRequest());
        Assert.Equal(HttpStatusCode.OK, legacyResaveResponse.StatusCode);
        var legacyResave = await legacyResaveResponse.Content
            .ReadFromJsonAsync<MeasurementProfileResponse>();
        Assert.NotNull(legacyResave);
        Assert.Equal(82, legacyResave.Measurements!["underbust"].Value);
        var retainedUnderbust = Assert.Single(
            legacyResave.MeasurementProvenance!,
            item => item.MeasurementKey == "underbust");
        Assert.Equal("camera-assisted-manual", retainedUnderbust.Source);
        Assert.Equal(saved.CaptureSessionId, retainedUnderbust.CaptureSessionId);
    }

    [Fact]
    public async Task SaveMeasurementProfile_InvalidValue_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = new SaveMeasurementProfileRequest
        {
            Source = "manual",
            ParticipantIsAdult = true,
            ConsentAccepted = true,
            Values = new MeasurementValuesRequest
            {
                Chest = 0,
                Waist = 74,
                Hips = 100,
                Shoulder = 40,
                Arm = 58,
                BlouseLength = 38,
                SkirtLength = 100,
            },
        };

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("neck")]
    [InlineData("not-in-catalogue")]
    public async Task SaveMeasurementProfile_UnsupportedAdditionalMeasurement_ReturnsBadRequest(
        string measurementKey)
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = CreateManualRequest(
            additionalMeasurements: new Dictionary<string, decimal>
            {
                [measurementKey] = 80,
            });

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveMeasurementProfile_OutOfRangeAdditionalMeasurement_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = CreateManualRequest(
            additionalMeasurements: new Dictionary<string, decimal>
            {
                ["underbust"] = 20,
            });

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MeasurementProfile_RequiresTokenAndCanBeDeleted()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var profileId = Guid.NewGuid();
        const string accessToken = "test-measurement-access-token-with-enough-entropy";
        client.DefaultRequestHeaders.Add("X-Measurement-Access-Token", accessToken);
        var request = new SaveMeasurementProfileRequest
        {
            Source = "manual",
            ParticipantIsAdult = true,
            ConsentAccepted = true,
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
        };
        var saveResponse = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            request);
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        using var unauthorizedClient = factory.CreateClient();
        unauthorizedClient.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "different-measurement-access-token-with-entropy");
        var unauthorizedSave = await unauthorizedClient.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            request);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedSave.StatusCode);

        var deleteResponse = await client.DeleteAsync($"/api/measurement-profiles/{profileId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(
            HttpStatusCode.NotFound,
            (await client.GetAsync($"/api/measurement-profiles/{profileId}")).StatusCode);
    }

    [Fact]
    public async Task SaveMeasurementProfile_WithoutConsent_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = new SaveMeasurementProfileRequest
        {
            ParticipantIsAdult = true,
            ConsentAccepted = false,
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
        };

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveCameraAssistedProfile_WithoutCaptureContext_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = new SaveMeasurementProfileRequest
        {
            ParticipantIsAdult = true,
            ConsentAccepted = true,
            Source = "camera-assisted-manual",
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
        };

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveCameraAssistedProfile_WithOutOfRangeCaptureContext_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");
        var request = new SaveMeasurementProfileRequest
        {
            ParticipantIsAdult = true,
            ConsentAccepted = true,
            Source = "camera-assisted-manual",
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
            CaptureContext = new MeasurementCaptureContextRequest
            {
                HeightCm = 90,
                WeightKg = 62,
            },
        };

        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveMeasurementProfile_UnknownCaptureSessionId_IsRejected()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        var profileId = Guid.NewGuid();
        const string accessToken = "test-measurement-access-token-with-enough-entropy";
        client.DefaultRequestHeaders.Add("X-Measurement-Access-Token", accessToken);

        var saveRequest = CreateManualRequest(captureSessionId: Guid.NewGuid());
        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{profileId}",
            saveRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SaveMeasurementProfile_ConflictingCaptureSessionInputs_ReturnsBadRequest()
    {
        using var factory = new FitloomApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(
            "X-Measurement-Access-Token",
            "test-measurement-access-token-with-enough-entropy");

        var request = new SaveMeasurementProfileRequest
        {
            Source = "manual",
            ParticipantIsAdult = true,
            ConsentAccepted = true,
            CaptureSessionId = Guid.NewGuid(),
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
            CaptureSession = new CaptureReadinessRequest
            {
                ProtocolVersion = "capture-protocol-v1",
                CalibrationMethod = "none",
                Views = [],
            }
        };
        var response = await client.PutAsJsonAsync(
            $"/api/measurement-profiles/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static SaveMeasurementProfileRequest CreateManualRequest(
        Guid? captureSessionId = null,
        IReadOnlyDictionary<string, decimal>? additionalMeasurements = null) =>
        new()
        {
            Source = "manual",
            ParticipantIsAdult = true,
            ConsentAccepted = true,
            CaptureSessionId = captureSessionId,
            AdditionalMeasurements = additionalMeasurements
                ?? new Dictionary<string, decimal>(StringComparer.Ordinal),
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
        };

    private static CaptureViewRequest CreateReadyView(string view, decimal confidence = 0.95m) =>
        new()
        {
            View = view,
            FramingStatus = "full-body-ready",
            StabilityStatus = "stable",
            Confidence = confidence,
            LightingQuality = 0.90m,
            BlurQuality = 0.90m,
        };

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
