using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public interface IMeasurementCalculationService
{
    MeasurementCalculationResponse Calculate(MeasurementCalculationRequest request);
}
