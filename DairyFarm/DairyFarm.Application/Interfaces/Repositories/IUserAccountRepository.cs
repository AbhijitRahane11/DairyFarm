
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IUserAccountRepository
{
    Task<UserAccountCreationResult> CreateUserAccountAsync(
        int personId,
        string passwordHash,
        string roleName,
        int assignedByAppUserId,
        CancellationToken cancellationToken = default);
}
