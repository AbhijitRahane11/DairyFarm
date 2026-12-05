using DairyFarm.Application.DTOs.Authentication;

namespace DairyFarm.Application.Interfaces.Services;

public interface IJwtTokenService
{
    AccessTokenResult GenerateAccessToken(
        int appUserId,
        int personId,
        IReadOnlyCollection<string> roles,
        Guid securityStamp,
        bool mustChangePassword);
}