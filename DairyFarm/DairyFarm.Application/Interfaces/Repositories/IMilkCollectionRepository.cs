using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
namespace DairyFarm.Application.Interfaces.Repositories;

public interface IMilkCollectionRepository
{
    Task<MilkCollectionCreationResult> CreateAsync(int collectorAppUserId, CreateMilkCollectionRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetFarmerHistoryForAdminAsync(int farmerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyMilkHistoryAsync(int farmerAppUserId, CancellationToken cancellationToken = default);

    Task<MilkCollectionUpdateResult> UpdateAsync(int milkCollectionId, UpdateMilkCollectionRequest request, int appUserId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CollectorMilkCollectionResponse>> GetMyDailyCollectionsAsync(int collectorAppUserId, DateOnly collectionDate, string shift, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyFarmerHistoryAsync(int collectorAppUserId, int farmerId, CancellationToken cancellationToken = default);

    Task<AdminMilkCollectionReportResponse> GetAdminReportAsync(AdminMilkCollectionReportRequest request, CancellationToken cancellationToken = default);

}
