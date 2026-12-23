using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/measurement-catalogue")]
public sealed class MeasurementCatalogueController(IMeasurementCatalogueService catalogueService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(MeasurementCatalogueResponse), StatusCodes.Status200OK)]
    public ActionResult<MeasurementCatalogueResponse> Get() =>
        Ok(catalogueService.GetCatalogue());
}
