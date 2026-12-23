using Fitloom.Api.DTOs;

namespace Fitloom.Api.Services;

public interface IMeasurementProfileService
{
    Task<MeasurementProfileResponse?> GetAsync(
        Guid profileId,
        string accessToken,
        CancellationToken cancellationToken);

    Task<MeasurementProfileResponse?> SaveAsync(
        Guid profileId,
        string accessToken,
        SaveMeasurementProfileRequest request,
        CancellationToken cancellationToken);

    Task<bool?> DeleteAsync(
        Guid profileId,
        string accessToken,
        CancellationToken cancellationToken);

    Task<MeasurementProfileResponse?> UpdateMeasurementAsync(
        Guid profileId,
        string accessToken,
        string measurementKey,
        UpdateMeasurementRequest request,
        CancellationToken cancellationToken);

    Task<MeasurementHistoryResponse?> GetMeasurementHistoryAsync(
        Guid profileId,
        string accessToken,
        string measurementKey,
        CancellationToken cancellationToken);
}
