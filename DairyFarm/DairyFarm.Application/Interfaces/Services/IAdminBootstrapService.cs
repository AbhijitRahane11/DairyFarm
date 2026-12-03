
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IAdminBootstrapService
{
    Task<BootstrapAdminCreationResult> CreateInitialAdminAsync(
        BootstrapAdminRequest request,
        CancellationToken cancellationToken = default);
}
