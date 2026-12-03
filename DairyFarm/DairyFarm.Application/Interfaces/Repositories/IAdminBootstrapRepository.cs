
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IAdminBootstrapRepository
{
    Task<BootstrapAdminCreationResult> CreateInitialAdminAsync(
        int personId,
        string passwordHash,
        CancellationToken cancellationToken = default);
}
