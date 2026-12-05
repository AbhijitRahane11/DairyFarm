
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IUserAccountService
{
    Task<UserAccountCreationResult> CreateUserAccountAsync(
        int assignedByAppUserId,
        CreateUserAccountRequest request,
        CancellationToken cancellationToken = default);
}
