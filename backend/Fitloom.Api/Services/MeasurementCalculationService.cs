using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public sealed class MeasurementCalculationService : IMeasurementCalculationService
{
    public MeasurementCalculationResponse Calculate(MeasurementCalculationRequest request)
    {
        return new MeasurementCalculationResponse(
            "not-ready",
            false,
            [],
            ["automatic-results-not-validated", "reconstruction-not-implemented"],
            "No validated reconstruction or Fitloom-owned measurement model is available. No arbitrary measurements were generated.");
    }
}
