using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public sealed class CaptureReadinessService : ICaptureReadinessService
{
    private static readonly string[] RequiredViews = ["front", "left", "back", "right"];

    public CaptureReadinessResponse Evaluate(CaptureReadinessRequest request)
    {
        if (request.CaptureMode == "guided-rotation-video")
        {
            return new CaptureReadinessResponse(
                IsComplete: false,
                AllowsAutomaticMeasurement: false,
                Status: "rotation-video-not-supported",
                MissingViews: RequiredViews,
                RetakeViews: [],
                Message: "Guided rotation-video capture is not implemented. Use the four-view workflow.");
        }

        var presentViews = request.Views
            .Select(view => view.View)
            .ToHashSet(StringComparer.Ordinal);
        var missingViews = RequiredViews
            .Where(view => !presentViews.Contains(view))
            .ToArray();

        var retakeViews = request.Views
            .Where(view =>
                view.FramingStatus is not "full-body-ready"
                || view.StabilityStatus is not "stable"
                || view.Confidence is < 0.85m
                || view.LightingQuality is < 0.70m
                || view.BlurQuality is < 0.70m)
            .Select(view => view.View)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        var missingQualityEvidence = request.Views.Any(view =>
            view.Confidence is null
            || view.LightingQuality is null
            || view.BlurQuality is null);

        if (missingViews.Length > 0 || retakeViews.Length > 0)
        {
            return new CaptureReadinessResponse(
                IsComplete: false,
                AllowsAutomaticMeasurement: false,
                Status: "insufficient",
                MissingViews: missingViews,
                RetakeViews: retakeViews,
                Message: "One or more required views are missing or fail the framing/stability checks. Retake the listed views.");
        }

        if (request.CalibrationMethod == "none")
        {
            return new CaptureReadinessResponse(
                IsComplete: false,
                AllowsAutomaticMeasurement: false,
                Status: "uncalibrated",
                MissingViews: [],
                RetakeViews: [],
                Message: "All four views were provided, but no scale calibration was declared. Measurements are unavailable; use manual measurement.");
        }

        if (missingQualityEvidence)
        {
            return new CaptureReadinessResponse(
                IsComplete: false,
                AllowsAutomaticMeasurement: false,
                Status: "uncertain",
                MissingViews: [],
                RetakeViews: [],
                Message: "Capture-quality evidence is incomplete. Measurements are unavailable; retake or use manual measurement.");
        }

        return new CaptureReadinessResponse(
            IsComplete: true,
            AllowsAutomaticMeasurement: false,
            Status: "complete-but-model-not-ready",
            MissingViews: [],
            RetakeViews: [],
            Message: "Declared capture checks pass, but no validated measurement model exists. Automatic output remains disabled.");
    }
}
