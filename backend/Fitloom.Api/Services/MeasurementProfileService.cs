using System.Security.Cryptography;
using System.Text;
using Fitloom.Api.Data;
using Fitloom.Api.DTOs;
using Fitloom.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitloom.Api.Services;

public sealed class MeasurementProfileService(
    FitloomDbContext dbContext,
    ICaptureReadinessService captureReadinessService,
    IMeasurementCatalogueService measurementCatalogueService)
    : IMeasurementProfileService
{
    private const string ConsentVersion = "measurement-storage-v1";

    private static readonly string[] MeasurementKeys =
    [
        "chest",
        "waist",
        "hips",
        "shoulder",
        "arm",
        "blouseLength",
        "skirtLength",
    ];
    private static readonly string[] OptionalCaptureKeys = ["heightCm", "weightKg"];

    public async Task<MeasurementProfileResponse?> GetAsync(
        Guid profileId,
        string accessToken,
        CancellationToken cancellationToken)
    {
        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(profile => profile.Id == profileId, cancellationToken);
        if (profile is null || !HasValidToken(profile, accessToken))
        {
            return null;
        }

        var measurementRows = await dbContext.Measurements
            .Where(measurement => measurement.ProfileId == profileId)
            .ToListAsync(cancellationToken);
        var measurements = measurementRows.ToDictionary(
            measurement => measurement.MeasurementKey,
            measurement => measurement.Value);

        if (MeasurementKeys.Any(key => !measurements.ContainsKey(key))
            || OptionalCaptureKeys.Any(key => measurements.ContainsKey(key))
            && OptionalCaptureKeys.Any(key => !measurements.ContainsKey(key)))
        {
            return null;
        }

        return CreateResponse(profile, measurementRows);
    }

    public async Task<MeasurementProfileResponse?> SaveAsync(
        Guid profileId,
        string accessToken,
        SaveMeasurementProfileRequest request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(existing => existing.Id == profileId, cancellationToken);
        if (profile is null)
        {
            profile = new MeasurementProfile
            {
                Id = profileId,
                AccessTokenHash = HashToken(accessToken),
                Name = "My measurements",
                Unit = "cm",
                Source = request.Source,
                ConsentVersion = ConsentVersion,
                ConsentAcceptedAtUtc = now,
                CreatedAt = now,
                UpdatedAt = now,
            };
            dbContext.MeasurementProfiles.Add(profile);
        }
        else
        {
            if (!HasValidToken(profile, accessToken))
            {
                return null;
            }

            profile.Unit = "cm";
            profile.Source = request.Source;
            profile.ConsentVersion = ConsentVersion;
            profile.ConsentAcceptedAtUtc = now;
            profile.UpdatedAt = now;
        }

        Guid? captureSessionId = request.CaptureSessionId;
        if (request.CaptureSession is { } captureSessionRequest)
        {
            var readiness = captureReadinessService.Evaluate(captureSessionRequest);
            var sessionId = Guid.NewGuid();
            var session = new CaptureSession
            {
                Id = sessionId,
                ProfileId = profileId,
                CaptureMode = captureSessionRequest.CaptureMode,
                ProtocolVersion = captureSessionRequest.ProtocolVersion,
                CalibrationMethod = captureSessionRequest.CalibrationMethod,
                ReadinessStatus = readiness.Status,
                AssessmentSource = "client-heuristic",
                AssessmentModelVersion = null,
                CreatedAtUtc = now,
                Views = captureSessionRequest.Views
                    .Select(view => new CaptureSessionView
                    {
                        CaptureSessionId = sessionId,
                        View = view.View,
                        FramingStatus = view.FramingStatus,
                        StabilityStatus = view.StabilityStatus,
                        Confidence = view.Confidence,
                        LightingQuality = view.LightingQuality,
                        BlurQuality = view.BlurQuality,
                    })
                    .ToList(),
            };

            dbContext.CaptureSessions.Add(session);
            captureSessionId = session.Id;
        }
        else if (captureSessionId.HasValue)
        {
            var sessionExists = await dbContext.CaptureSessions.AnyAsync(
                session => session.Id == captureSessionId.Value
                    && session.ProfileId == profileId,
                cancellationToken);
            if (!sessionExists)
            {
                return null;
            }
        }

        var existingMeasurements = await dbContext.Measurements
            .Where(measurement => measurement.ProfileId == profileId)
            .ToDictionaryAsync(measurement => measurement.MeasurementKey, cancellationToken);

        var values = request.Values;
        var measurements = new Dictionary<string, (decimal Value, string Unit)>
        {
            ["chest"] = (values.Chest, "cm"),
            ["waist"] = (values.Waist, "cm"),
            ["hips"] = (values.Hips, "cm"),
            ["shoulder"] = (values.Shoulder, "cm"),
            ["arm"] = (values.Arm, "cm"),
            ["blouseLength"] = (values.BlouseLength, "cm"),
            ["skirtLength"] = (values.SkirtLength, "cm"),
        };
        if (request.CaptureContext is { } captureContext)
        {
            measurements["heightCm"] = (captureContext.HeightCm, "cm");
            measurements["weightKg"] = (captureContext.WeightKg, "kg");
        }

        foreach (var (key, value) in request.AdditionalMeasurements)
        {
            var definition = measurementCatalogueService.GetMeasurementDefinition(key);
            if (definition is null || definition.Availability != "manual-supported")
            {
                throw new InvalidOperationException(
                    $"Measurement '{key}' was not validated for profile persistence.");
            }

            measurements[key] = (value, definition.Unit);
        }

        var managedKeys = MeasurementKeys.Concat(OptionalCaptureKeys)
            .ToHashSet(StringComparer.Ordinal);
        var savedKeys = new HashSet<string>(measurements.Keys, StringComparer.Ordinal);
        foreach (var (key, existing) in existingMeasurements)
        {
            if (managedKeys.Contains(key) && !savedKeys.Contains(key))
            {
                dbContext.Measurements.Remove(existing);
            }
        }

        foreach (var (key, measurement) in measurements)
        {
            if (existingMeasurements.TryGetValue(key, out var existing))
            {
                existing.Value = measurement.Value;
                existing.Unit = measurement.Unit;
                existing.Source = request.Source;
                existing.CaptureSessionId = captureSessionId;
                existing.ModelVersion = null;
                existing.Confidence = null;
                existing.VerificationStatus = "unverified";
                existing.RecordedAt = now;
                continue;
            }

            dbContext.Measurements.Add(new Measurement
            {
                Id = Guid.NewGuid(),
                ProfileId = profileId,
                MeasurementKey = key,
                Value = measurement.Value,
                Unit = measurement.Unit,
                Source = request.Source,
                CaptureSessionId = captureSessionId,
                ModelVersion = null,
                Confidence = null,
                VerificationStatus = "unverified",
                RecordedAt = now,
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetAsync(profileId, accessToken, cancellationToken);
    }

    public async Task<bool?> DeleteAsync(
        Guid profileId,
        string accessToken,
        CancellationToken cancellationToken)
    {
        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(existing => existing.Id == profileId, cancellationToken);
        if (profile is null)
        {
            return false;
        }

        if (!HasValidToken(profile, accessToken))
        {
            return null;
        }

        var measurements = await dbContext.Measurements
            .Where(measurement => measurement.ProfileId == profileId)
            .ToListAsync(cancellationToken);
        dbContext.Measurements.RemoveRange(measurements);
        dbContext.MeasurementProfiles.Remove(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<MeasurementProfileResponse?> UpdateMeasurementAsync(
        Guid profileId,
        string accessToken,
        string measurementKey,
        UpdateMeasurementRequest request,
        CancellationToken cancellationToken)
    {
        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(existing => existing.Id == profileId, cancellationToken);
        if (profile is null) return null;
        if (!HasValidToken(profile, accessToken)) return null;

        var measurement = await dbContext.Measurements
            .SingleOrDefaultAsync(
                existing => existing.ProfileId == profileId
                    && existing.MeasurementKey == measurementKey,
                cancellationToken);
        if (measurement is null) return null;

        var unit = request.Unit.Trim().ToLowerInvariant();
        if (unit != "cm" && unit != "in")
        {
            throw new ArgumentException("Unit must be cm or in.");
        }

        var canonicalValue = unit == "in" ? request.Value * 2.54m : request.Value;
        if (canonicalValue <= 0)
        {
            throw new ArgumentException("Corrected measurement must be greater than zero.");
        }

        var definition = measurementCatalogueService.GetMeasurementDefinition(measurementKey);
        if (definition is not null
            && definition.MinimumPlausibleValue.HasValue
            && definition.MaximumPlausibleValue.HasValue)
        {
            if (canonicalValue < definition.MinimumPlausibleValue
                || canonicalValue > definition.MaximumPlausibleValue)
            {
                throw new ArgumentException(
                    $"'{measurementKey}' must be between {definition.MinimumPlausibleValue} and {definition.MaximumPlausibleValue} cm.");
            }
        }

        var originalValue = measurement.Value;
        var now = DateTime.UtcNow;
        measurement.Value = decimal.Round(canonicalValue, 3);
        measurement.Unit = "cm";
        measurement.Source = "manual-corrected";
        measurement.VerificationStatus = "manual-corrected";
        measurement.RecordedAt = now;
        measurement.ModelVersion = null;
        measurement.Confidence = null;
        profile.UpdatedAt = now;

        dbContext.MeasurementCorrections.Add(new MeasurementCorrection
        {
            Id = Guid.NewGuid(),
            ProfileId = profileId,
            MeasurementId = measurement.Id,
            MeasurementKey = measurementKey,
            OriginalValue = originalValue,
            CorrectedValue = measurement.Value,
            Unit = "cm",
            Source = "manual-corrected",
            RecordedAtUtc = now,
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetAsync(profileId, accessToken, cancellationToken);
    }

    public async Task<MeasurementHistoryResponse?> GetMeasurementHistoryAsync(
        Guid profileId,
        string accessToken,
        string measurementKey,
        CancellationToken cancellationToken)
    {
        var profile = await dbContext.MeasurementProfiles
            .SingleOrDefaultAsync(existing => existing.Id == profileId, cancellationToken);
        if (profile is null || !HasValidToken(profile, accessToken)) return null;

        var history = await dbContext.MeasurementCorrections
            .Where(correction => correction.ProfileId == profileId
                && correction.MeasurementKey == measurementKey)
            .OrderByDescending(correction => correction.RecordedAtUtc)
            .Select(correction => new MeasurementHistoryEntryResponse(
                correction.Id,
                correction.OriginalValue,
                correction.CorrectedValue,
                correction.Unit,
                correction.Source,
                correction.RecordedAtUtc))
            .ToListAsync(cancellationToken);

        return new MeasurementHistoryResponse(profileId, measurementKey, history);
    }

    private static MeasurementProfileResponse CreateResponse(
        MeasurementProfile profile,
        IReadOnlyCollection<Measurement> measurementRows)
    {
        var values = measurementRows.ToDictionary(
            measurement => measurement.MeasurementKey,
            measurement => measurement.Value);
        var provenance = measurementRows
            .Select(measurement => new MeasurementProvenanceResponse(
                measurement.MeasurementKey,
                measurement.Source,
                measurement.CaptureSessionId,
                measurement.ModelVersion,
                measurement.Confidence,
                measurement.VerificationStatus,
                measurement.RecordedAt))
            .ToArray();

        return new MeasurementProfileResponse(
            profile.Id,
            profile.Unit,
            profile.Source,
            new MeasurementValuesResponse(
                values["chest"],
                values["waist"],
                values["hips"],
                values["shoulder"],
                values["arm"],
                values["blouseLength"],
                values["skirtLength"]),
            OptionalCaptureKeys.All(values.ContainsKey)
                ? new MeasurementCaptureContextResponse(values["heightCm"], values["weightKg"])
                : null,
            profile.UpdatedAt,
            provenance.Select(item => item.CaptureSessionId).FirstOrDefault(id => id.HasValue),
            provenance,
            measurementRows.ToDictionary(
                measurement => measurement.MeasurementKey,
                measurement => new MeasurementValueResponse(measurement.Value, measurement.Unit),
                StringComparer.Ordinal));
    }

    private static bool HasValidToken(MeasurementProfile profile, string accessToken)
    {
        var storedHash = Convert.FromHexString(profile.AccessTokenHash);
        var suppliedHash = SHA256.HashData(Encoding.UTF8.GetBytes(accessToken));
        return CryptographicOperations.FixedTimeEquals(storedHash, suppliedHash);
    }

    private static string HashToken(string accessToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(accessToken)));
}
