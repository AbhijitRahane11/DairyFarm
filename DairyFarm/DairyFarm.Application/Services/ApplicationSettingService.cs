
using System.Globalization;
using System.Text.Json;
using DairyFarm.Application.DTOs.Settings;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;

namespace DairyFarm.Application.Services;

public class ApplicationSettingService : IApplicationSettingService
{
    private readonly IApplicationSettingRepository _settingRepository;

    public ApplicationSettingService(IApplicationSettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    // 1. Retrieve settings.
    public async Task<IReadOnlyList<ApplicationSettingResponse>> GetAllAsync(string? category = null, CancellationToken cancellationToken = default)
    {
        return await _settingRepository.GetAllAsync(category, cancellationToken);
    }

    // 2. Update a setting.
    public async Task<ApplicationSettingUpdateResult> UpdateAsync(int settingId, UpdateApplicationSettingRequest request, int changedByAppUserId, CancellationToken cancellationToken = default)
    {
        // Validate request.
        if (request == null || settingId <= 0 || changedByAppUserId <= 0 || string.IsNullOrWhiteSpace(request.RowVersion))
        {
            return ApplicationSettingUpdateResult.InvalidRequest;
        }

        // Find the setting to identify its DataType.
        var settings = await _settingRepository.GetAllAsync(cancellationToken: cancellationToken);

        var setting = settings.SingleOrDefault(s => s.SettingId == settingId);

        if (setting == null)
        {
            return ApplicationSettingUpdateResult.SettingNotFound;
        }

        if (!setting.IsEditable)
        {
            return ApplicationSettingUpdateResult.SettingNotEditable;
        }

        if (!setting.IsActive)
        {
            return ApplicationSettingUpdateResult.SettingInactive;
        }

        // Validate the new value against the database-defined DataType.
        if (!IsValidSettingValue(setting.DataType, request.SettingValue))
        {
            return ApplicationSettingUpdateResult.InvalidValue;
        }

        // Decode the original RowVersion.
        byte[] expectedRowVersion;

        try
        {
            expectedRowVersion = Convert.FromBase64String(request.RowVersion);
        }
        catch (FormatException)
        {
            return ApplicationSettingUpdateResult.InvalidRequest;
        }

        // SQL Server ROWVERSION contains exactly 8 bytes.
        if (expectedRowVersion.Length != 8)
        {
            return ApplicationSettingUpdateResult.InvalidRequest;
        }

        // Send the update to the repository.
        return await _settingRepository.UpdateAsync(
            settingId,
            request.SettingValue,
            changedByAppUserId,
            request.ChangeReason,
            expectedRowVersion,
            cancellationToken);
    }

    // 3. Retrieve setting history.
    public async Task<IReadOnlyList<ApplicationSettingHistoryResponse>>
        GetHistoryAsync(int settingId, CancellationToken cancellationToken = default)
    {
        if (settingId <= 0)
        {
            throw new ArgumentException("Valid SettingId is required.");
        }

        return await _settingRepository.GetHistoryAsync(settingId, cancellationToken);
    }

    // 4. Validate values using their DataType.
    private static bool IsValidSettingValue(string dataType, string value)
    {
        if (string.IsNullOrWhiteSpace(dataType) || value == null)
        {
            return false;
        }

        switch (dataType.Trim().ToLowerInvariant())
        {
            case "string":
                return true;

            case "integer":
                return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);

            case "decimal":
                return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _);

            case "boolean":
                return bool.TryParse(value, out _);

            case "json":
                try
                {
                    using JsonDocument document = JsonDocument.Parse(value);

                    return true;
                }
                catch (JsonException)
                {
                    return false;
                }

            default:
                return false;
        }
    }
}
