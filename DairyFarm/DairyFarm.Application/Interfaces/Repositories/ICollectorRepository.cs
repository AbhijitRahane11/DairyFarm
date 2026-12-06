
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface ICollectorRepository
{
    Task<CollectorCreationResult> CreateAsync(
        int personId,
        CancellationToken cancellationToken = default);
}
