using DairyFarm.Application.DTOs.Settings;
using DairyFarm.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Services;

public interface IApplicationSettingService
{
    Task<IReadOnlyList<ApplicationSettingResponse>> GetAllAsync(string? category = null, CancellationToken cancellationToken = default);

    Task<ApplicationSettingUpdateResult> UpdateAsync(int settingId, UpdateApplicationSettingRequest request, int changeByAppUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationSettingHistoryResponse>> GetHistoryAsync(int settingId, CancellationToken cancellationToken);

}
