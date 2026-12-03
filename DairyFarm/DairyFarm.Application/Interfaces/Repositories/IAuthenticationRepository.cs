using DairyFarm.Application.DTOs.Authentication;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IAuthenticationRepository
{
    Task<LoginUserRecord?> GetUserForLoginAsync(string normalizedLoginIdentifier, CancellationToken cancellationToken = default);

    Task<int> RecordFailedLoginAsync(int appUserId, int maxFailedLoginAttempts, DateTime lockoutUntilUtc, CancellationToken cancellationToken = default);

    Task<bool> RecordSuccessfulLoginAsync(int appUserId, DateTime loginAtUtc, CancellationToken cancellationToken = default);

    Task<bool> UpdatePasswordHashAsync(int appUserId, string newPasswordHash, CancellationToken cancellationToken = default);
}