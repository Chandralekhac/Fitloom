using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/capture-readiness")]
public sealed class CaptureReadinessController(ICaptureReadinessService service)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CaptureReadinessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<CaptureReadinessResponse> Evaluate(
        [FromBody] CaptureReadinessRequest request)
        => Ok(service.Evaluate(request));
}
