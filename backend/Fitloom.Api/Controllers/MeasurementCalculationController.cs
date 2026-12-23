using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/measurement-calculation")]
public sealed class MeasurementCalculationController(
    IMeasurementCalculationService calculationService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(MeasurementCalculationResponse), StatusCodes.Status200OK)]
    public ActionResult<MeasurementCalculationResponse> Calculate(
        [FromBody] MeasurementCalculationRequest request)
        => Ok(calculationService.Calculate(request));
}
