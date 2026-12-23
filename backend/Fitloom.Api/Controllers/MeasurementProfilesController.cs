using Fitloom.Api.DTOs;
using Fitloom.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/measurement-profiles")]
public sealed class MeasurementProfilesController(
    IMeasurementProfileService measurementProfileService,
    IMeasurementCatalogueService measurementCatalogueService) : ControllerBase
{
    [HttpGet("{profileId:guid}")]
    [ProducesResponseType(typeof(MeasurementProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeasurementProfileResponse>> Get(
        Guid profileId,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidRequest(profileId, accessToken))
        {
            return Unauthorized();
        }

        var profile = await measurementProfileService.GetAsync(
            profileId,
            accessToken!,
            cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("{profileId:guid}")]
    [ProducesResponseType(typeof(MeasurementProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MeasurementProfileResponse>> Save(
        Guid profileId,
        [FromBody] SaveMeasurementProfileRequest request,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidRequest(profileId, accessToken))
        {
            return Unauthorized();
        }

        var measurementErrors = measurementCatalogueService.ValidateManualMeasurements(
            request.AdditionalMeasurements);
        if (measurementErrors.Count > 0)
        {
            return BadRequest(new ValidationProblemDetails(measurementErrors));
        }

        var profile = await measurementProfileService.SaveAsync(
            profileId,
            accessToken!,
            request,
            cancellationToken);
        return profile is null ? Unauthorized() : Ok(profile);
    }

    [HttpDelete("{profileId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(
        Guid profileId,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidRequest(profileId, accessToken))
        {
            return Unauthorized();
        }

        var deleted = await measurementProfileService.DeleteAsync(
            profileId,
            accessToken!,
            cancellationToken);
        return deleted switch
        {
            true => NoContent(),
            false => NotFound(),
            null => Unauthorized(),
        };
    }

    [HttpPatch("{profileId:guid}/measurements/{measurementKey}")]
    [ProducesResponseType(typeof(MeasurementProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeasurementProfileResponse>> UpdateMeasurement(
        Guid profileId,
        string measurementKey,
        [FromBody] UpdateMeasurementRequest request,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidRequest(profileId, accessToken))
        {
            return Unauthorized();
        }

        try
        {
            var profile = await measurementProfileService.UpdateMeasurementAsync(
                profileId,
                accessToken!,
                measurementKey,
                request,
                cancellationToken);
            return profile is null ? NotFound() : Ok(profile);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]> { ["value"] = [exception.Message] }));
        }
    }

    [HttpGet("{profileId:guid}/measurements/{measurementKey}/history")]
    [ProducesResponseType(typeof(MeasurementHistoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeasurementHistoryResponse>> GetMeasurementHistory(
        Guid profileId,
        string measurementKey,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidRequest(profileId, accessToken))
        {
            return Unauthorized();
        }

        var history = await measurementProfileService.GetMeasurementHistoryAsync(
            profileId,
            accessToken!,
            measurementKey,
            cancellationToken);
        return history is null ? NotFound() : Ok(history);
    }

    private static bool IsValidRequest(Guid profileId, string? accessToken) =>
        profileId != Guid.Empty && !string.IsNullOrWhiteSpace(accessToken) && accessToken.Length >= 32;
}
