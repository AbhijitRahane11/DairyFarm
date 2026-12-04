
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IPasswordChangeService
{
    Task<PasswordChangeResult> ChangePasswordAsync(int appUserId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}
