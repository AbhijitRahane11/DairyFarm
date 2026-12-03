
using DairyFarm.Application.DTOs.Authentication;

namespace DairyFarm.Application.Interfaces.Services;

public interface IAuthenticationService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
