using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public interface ICaptureReadinessService
{
    CaptureReadinessResponse Evaluate(CaptureReadinessRequest request);
}
