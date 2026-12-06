
using DairyFarm.Application.DTOs.Collectors;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface ICollectorService
{
    Task<CollectorCreationResult> CreateAsync(
        CreateCollectorRequest request,
        CancellationToken cancellationToken = default);
}
