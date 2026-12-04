
using DairyFarm.Application.DTOs.Authentication;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IPasswordChangeRepository
{
    Task<PasswordChangeUserRecord?> GetUserForPasswordChangeAsync(int appUserId, CancellationToken cancellationToken = default);

    Task<bool> UpdatePasswordAsync(int appUserId, string newPasswordHash, CancellationToken cancellationToken = default);
}
