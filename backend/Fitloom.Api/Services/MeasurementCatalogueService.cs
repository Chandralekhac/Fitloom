using Fitloom.Api.DTOs;
using Fitloom.Api.Configuration;
using Microsoft.Extensions.Options;

namespace Fitloom.Api.Services;

public interface IMeasurementCatalogueService
{
    MeasurementCatalogueResponse GetCatalogue();

    MeasurementDefinitionResponse? GetMeasurementDefinition(string key);

    Dictionary<string, string[]> ValidateManualMeasurements(
        IReadOnlyDictionary<string, decimal> measurements);
}

public sealed class MeasurementCatalogueService(
    IOptions<MeasurementCatalogueOptions> catalogueOptions) : IMeasurementCatalogueService
{
    public MeasurementCatalogueResponse GetCatalogue()
    {
        var options = catalogueOptions.Value;
        Validate(options);
        var measurements = options.Measurements
            .Select(measurement => new MeasurementDefinitionResponse(
                measurement.Key,
                measurement.DisplayName,
                measurement.Domain,
                measurement.Kind,
                measurement.Unit,
                measurement.Availability,
                measurement.MinimumPlausibleValue,
                measurement.MaximumPlausibleValue,
                measurement.Guidance))
            .ToArray();
        var categories = options.Categories
            .Select(category => new GarmentMeasurementRequirementResponse(
                category.Key,
                category.DisplayName,
                category.ParentKey,
                category.RequirementStatus,
                category.RequiredMeasurements,
                category.OptionalMeasurements))
            .ToArray();

        return new MeasurementCatalogueResponse(
            options.Version,
            measurements,
            categories,
            [
                new("capture-guidance", "implemented-unvalidated",
                    "Provisional browser pose/framing heuristics", false),
                new("segmentation-landmarks", "not-started",
                    "No Fitloom-owned validated model", false),
                new("multi-view-calibration", "not-started",
                    "No calibrated scale protocol or implementation", false),
                new("3d-reconstruction", "not-started",
                    "No validated reconstruction model", false),
                new("circumference-estimation", "not-started",
                    "No trained model or held-out participant evidence", false),
                new("confidence-abstention", "designed",
                    "Automatic measurement output is disabled", false),
            ]);
    }

    public MeasurementDefinitionResponse? GetMeasurementDefinition(string key)
    {
        var options = catalogueOptions.Value;
        Validate(options);
        var measurement = options.Measurements.SingleOrDefault(
            item => string.Equals(item.Key, key, StringComparison.Ordinal));
        return measurement is null ? null : ToResponse(measurement);
    }

    public Dictionary<string, string[]> ValidateManualMeasurements(
        IReadOnlyDictionary<string, decimal> measurements)
    {
        var options = catalogueOptions.Value;
        Validate(options);
        var definitions = options.Measurements.ToDictionary(
            measurement => measurement.Key,
            StringComparer.Ordinal);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        foreach (var (key, value) in measurements)
        {
            if (!definitions.TryGetValue(key, out var definition))
            {
                errors[$"additionalMeasurements.{key}"] =
                    [$"'{key}' is not defined in the measurement catalogue."];
            }
            else if (definition.Availability != "manual-supported"
                || definition.MinimumPlausibleValue is null
                || definition.MaximumPlausibleValue is null)
            {
                errors[$"additionalMeasurements.{key}"] =
                    [$"'{key}' is not enabled for manual profile collection."];
            }
            else if (value < definition.MinimumPlausibleValue
                || value > definition.MaximumPlausibleValue)
            {
                errors[$"additionalMeasurements.{key}"] =
                    [$"'{key}' must be between {definition.MinimumPlausibleValue} and {definition.MaximumPlausibleValue} {definition.Unit}."];
            }
        }

        return errors;
    }

    private static MeasurementDefinitionResponse ToResponse(MeasurementDefinitionOptions measurement) =>
        new(
            measurement.Key,
            measurement.DisplayName,
            measurement.Domain,
            measurement.Kind,
            measurement.Unit,
            measurement.Availability,
            measurement.MinimumPlausibleValue,
            measurement.MaximumPlausibleValue,
            measurement.Guidance);

    private static void Validate(MeasurementCatalogueOptions options)
    {
        var measurementKeys = options.Measurements
            .Select(measurement => measurement.Key)
            .ToHashSet(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(options.Version)
            || measurementKeys.Count != options.Measurements.Count
            || measurementKeys.Contains(string.Empty))
        {
            throw new InvalidOperationException(
                "The measurement catalogue must have a version and unique, non-empty measurement keys.");
        }

        foreach (var measurement in options.Measurements)
        {
            if (measurement.Availability == "manual-supported"
                && (measurement.MinimumPlausibleValue is null
                    || measurement.MaximumPlausibleValue is null
                    || measurement.MinimumPlausibleValue >= measurement.MaximumPlausibleValue))
            {
                throw new InvalidOperationException(
                    $"Manual measurement '{measurement.Key}' must have an ordered plausibility range.");
            }
        }

        var categoryKeys = options.Categories
            .Select(category => category.Key)
            .ToHashSet(StringComparer.Ordinal);
        if (categoryKeys.Count != options.Categories.Count
            || categoryKeys.Contains(string.Empty))
        {
            throw new InvalidOperationException(
                "The garment catalogue must have unique, non-empty category keys.");
        }

        foreach (var category in options.Categories)
        {
            if (category.ParentKey is not null && !categoryKeys.Contains(category.ParentKey))
            {
                throw new InvalidOperationException(
                    $"Garment category '{category.Key}' references an unknown parent category.");
            }

            var required = category.RequiredMeasurements.ToHashSet(StringComparer.Ordinal);
            var optional = category.OptionalMeasurements.ToHashSet(StringComparer.Ordinal);
            if (required.Count != category.RequiredMeasurements.Count
                || optional.Count != category.OptionalMeasurements.Count
                || required.Overlaps(optional)
                || required.Concat(optional).Any(key => !measurementKeys.Contains(key)))
            {
                throw new InvalidOperationException(
                    $"Garment category '{category.Key}' has duplicate or unknown measurement requirements.");
            }
        }
    }
}
