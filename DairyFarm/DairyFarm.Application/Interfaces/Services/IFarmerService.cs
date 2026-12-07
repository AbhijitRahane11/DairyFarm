
using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IFarmerService
{
    Task<FarmerCreationResult> CreateOrAssignAsync(int collectorAppUserId, CreateFarmerRequest request, CancellationToken cancellationToken = default);
}
