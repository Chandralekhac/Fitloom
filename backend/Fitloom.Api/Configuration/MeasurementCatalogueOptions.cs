namespace Fitloom.Api.Configuration;

public sealed class MeasurementCatalogueOptions
{
    public const string SectionName = "MeasurementCatalogue";

    public string Version { get; set; } = string.Empty;

    public List<MeasurementDefinitionOptions> Measurements { get; set; } = [];

    public List<GarmentCategoryOptions> Categories { get; set; } = [];
}

public sealed class MeasurementDefinitionOptions
{
    public string Key { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string Domain { get; set; } = string.Empty;

    public string Kind { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public string Availability { get; set; } = string.Empty;

    public decimal? MinimumPlausibleValue { get; set; }

    public decimal? MaximumPlausibleValue { get; set; }

    public string Guidance { get; set; } = string.Empty;
}

public sealed class GarmentCategoryOptions
{
    public string Key { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? ParentKey { get; set; }

    public string RequirementStatus { get; set; } = string.Empty;

    public List<string> RequiredMeasurements { get; set; } = [];

    public List<string> OptionalMeasurements { get; set; } = [];
}
