
using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IFarmerService
{
    Task<FarmerCreationResult> CreateOrAssignAsync(int collectorAppUserId, CreateFarmerRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FarmerSearchResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FarmerSearchResponse>> GetAssignedFarmersAsync(int collectorAppUserId, string shift, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdminFarmerListResponse>> GetAllForAdminAsync(CancellationToken cancellationToken = default);

}
