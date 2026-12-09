
using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IMilkCollectionService
{
    Task<MilkCollectionCreationResult> CreateAsync(int collectorAppUserId, CreateMilkCollectionRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetFarmerHistoryForAdminAsync(int farmerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyMilkHistoryAsync(int farmerAppUserId, CancellationToken cancellationToken = default);


    Task<MilkCollectionUpdateResult> UpdateAsync(int milkCollectionId, UpdateMilkCollectionRequest request, int appUserId, bool isAdmin, CancellationToken cancellationToken = default);

}
