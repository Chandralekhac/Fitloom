using Fitloom.Api.Data;
using Fitloom.Api.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Reflection;

namespace Fitloom.Api.Tests;

public sealed class CatalogMigrationModelTests
{
    [Fact]
    public void LatestMigrationAndSnapshot_MatchCurrentEfModel()
    {
        var options = new DbContextOptionsBuilder<FitloomDbContext>()
            .UseNpgsql("Host=localhost;Database=fitloom;Username=fitloom;Password=not-used")
            .Options;
        using var dbContext = new FitloomDbContext(options);
        var migrationsAssembly = dbContext.GetService<IMigrationsAssembly>();
        var modelDiffer = dbContext.GetService<IMigrationsModelDiffer>();
        var runtimeInitializer = dbContext.GetService<IModelRuntimeInitializer>();
        var currentModel = dbContext.GetService<IDesignTimeModel>().Model.GetRelationalModel();

        Assert.NotNull(migrationsAssembly.ModelSnapshot);
        Assert.Empty(modelDiffer.GetDifferences(
            runtimeInitializer.Initialize(
                migrationsAssembly.ModelSnapshot.Model,
                designTime: true).GetRelationalModel(),
            currentModel));

        var migration = migrationsAssembly.CreateMigration(
            typeof(AddMeasurementCorrectionAndCaptureProcessing).GetTypeInfo(),
            dbContext.Database.ProviderName!);
        Assert.Empty(modelDiffer.GetDifferences(
            runtimeInitializer.Initialize(
                migration.TargetModel,
                designTime: true).GetRelationalModel(),
            currentModel));
    }

    [Fact]
    public void AdditiveMigration_BackfillsProvenanceAndAddsCaptureTables()
    {
        var options = new DbContextOptionsBuilder<FitloomDbContext>()
            .UseNpgsql("Host=localhost;Database=fitloom;Username=fitloom;Password=not-used")
            .Options;
        using var dbContext = new FitloomDbContext(options);
        var migrator = dbContext.GetService<IMigrator>();
        var script = migrator.GenerateScript(
            "20261102150915_AddMeasurementConsent",
            "20261201094617_AddCaptureSessionsAndMeasurementProvenance");

        Assert.Contains("UPDATE \"Measurements\"", script);
        Assert.Contains("FROM \"MeasurementProfiles\"", script);
        Assert.Contains("CREATE TABLE \"CaptureSessions\"", script);
        Assert.Contains("CREATE TABLE \"CaptureSessionViews\"", script);
        Assert.DoesNotContain("DROP TABLE \"Measurements\"", script);
    }
}
