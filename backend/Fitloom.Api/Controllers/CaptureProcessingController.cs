using System.Security.Cryptography;
using System.Text;
using Fitloom.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitloom.Api.Controllers;

[ApiController]
[Route("api/capture-sessions")]
public sealed class CaptureProcessingController(FitloomDbContext dbContext) : ControllerBase
{
    [HttpGet("{captureSessionId:guid}/processing")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProcessing(
        Guid captureSessionId,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        if (captureSessionId == Guid.Empty || string.IsNullOrWhiteSpace(accessToken) || accessToken.Length < 32)
        {
            return Unauthorized();
        }

        var session = await dbContext.CaptureSessions
            .SingleOrDefaultAsync(item => item.Id == captureSessionId, cancellationToken);
        if (session is null) return NotFound();

        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(item => item.Id == session.ProfileId, cancellationToken);
        if (profile is null || !HasValidToken(profile.AccessTokenHash, accessToken))
        {
            return Unauthorized();
        }

        return Ok(new
        {
            captureSessionId,
            processingStatus = session.ProcessingStatus,
            processingErrorCode = session.ProcessingErrorCode,
            processedAtUtc = session.ProcessedAtUtc,
            automaticMeasurementAvailable = false,
            message = "Capture processing is not implemented. The session metadata is stored; no reconstruction or measurement was produced.",
        });
    }

    [HttpPost("{captureSessionId:guid}/processing")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartProcessing(
        Guid captureSessionId,
        [FromHeader(Name = "X-Measurement-Access-Token")] string? accessToken,
        CancellationToken cancellationToken)
    {
        var getResult = await GetProcessing(captureSessionId, accessToken, cancellationToken);
        if (getResult is not OkObjectResult ok)
        {
            return getResult;
        }

        var session = await dbContext.CaptureSessions
            .SingleAsync(item => item.Id == captureSessionId, cancellationToken);
        session.ProcessingStatus = "not-ready";
        session.ProcessingErrorCode = "validated-model-not-installed";
        session.ProcessedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            captureSessionId,
            processingStatus = "not-ready",
            processingErrorCode = "validated-model-not-installed",
            processedAtUtc = session.ProcessedAtUtc,
            automaticMeasurementAvailable = false,
            message = "Processing was not started because no validated reconstruction and measurement model is installed.",
        });
    }

    private static bool HasValidToken(string storedHash, string accessToken)
    {
        var suppliedHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(accessToken))).ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(storedHash),
            Encoding.UTF8.GetBytes(suppliedHash));
    }
}
