
using DairyFarm.Application.DTOs.Settings;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IApplicationSettingRepository
{
    // Retrieve all application settings.
    Task<IReadOnlyList<ApplicationSettingResponse>> GetAllAsync(string? category = null, CancellationToken cancellationToken = default);

    // Update an existing setting.
    Task<ApplicationSettingUpdateResult> UpdateAsync(int settingId, string settingValue, int changedByAppUserId, string? changeReason, byte[] expectedRowVersion, CancellationToken cancellationToken = default);

    // Retrieve setting change history.
    Task<IReadOnlyList<ApplicationSettingHistoryResponse>> GetHistoryAsync(int settingId, CancellationToken cancellationToken = default);
}
