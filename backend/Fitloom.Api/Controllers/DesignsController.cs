using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DesignsController(IDesignService designService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(DesignResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DesignResponse>> Create(
        [FromBody] CreateDesignRequest request,
        CancellationToken cancellationToken)
    {
        var design = await designService.CreateAsync(request.Description, cancellationToken);
        var response = new DesignResponse(
            design.Id,
            design.Description,
            design.CreatedAtUtc);

        return CreatedAtAction(nameof(GetById), new { id = design.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DesignResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DesignResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var designs = await designService.GetAllAsync(cancellationToken);
        return Ok(designs.Select(design => new DesignResponse(
            design.Id,
            design.Description,
            design.CreatedAtUtc)));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DesignResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DesignResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var design = await designService.GetByIdAsync(id, cancellationToken);
        if (design is null)
        {
            return NotFound();
        }

        return Ok(new DesignResponse(
            design.Id,
            design.Description,
            design.CreatedAtUtc));
    }
}
