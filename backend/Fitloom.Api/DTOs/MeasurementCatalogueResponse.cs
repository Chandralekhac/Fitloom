namespace Fitloom.Api.DTOs;

public sealed record MeasurementCatalogueResponse(
    string Version,
    IReadOnlyList<MeasurementDefinitionResponse> Measurements,
    IReadOnlyList<GarmentMeasurementRequirementResponse> Garments,
    IReadOnlyList<MeasurementModelStatusResponse> ModelComponents);

public sealed record MeasurementDefinitionResponse(
    string Key,
    string DisplayName,
    string Domain,
    string Kind,
    string Unit,
    string Availability,
    decimal? MinimumPlausibleValue,
    decimal? MaximumPlausibleValue,
    string Guidance);

public sealed record GarmentMeasurementRequirementResponse(
    string GarmentKey,
    string DisplayName,
    string? ParentKey,
    string RequirementStatus,
    IReadOnlyList<string> RequiredMeasurements,
    IReadOnlyList<string> OptionalMeasurements);

public sealed record MeasurementModelStatusResponse(
    string Component,
    string Status,
    string Evidence,
    bool AcceptsAutomaticOutput);
