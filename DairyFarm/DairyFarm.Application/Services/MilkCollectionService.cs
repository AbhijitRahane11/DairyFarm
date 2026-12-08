
using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;

namespace DairyFarm.Application.Services;

public class MilkCollectionService : IMilkCollectionService
{
    private readonly IMilkCollectionRepository _milkCollectionRepository;

    public MilkCollectionService(
        IMilkCollectionRepository milkCollectionRepository)
    {
        _milkCollectionRepository = milkCollectionRepository;
    }

    public async Task<MilkCollectionCreationResult> CreateAsync(
        int collectorAppUserId,
        CreateMilkCollectionRequest request,
        CancellationToken cancellationToken = default)
    {
        // Step 1: Validate request.
        if (request == null || collectorAppUserId <= 0)
        {
            return MilkCollectionCreationResult.InvalidRequest;
        }

        // Step 2: Validate shift.
        if (string.Equals(
            request.Shift?.Trim(),
            "Morning",
            StringComparison.OrdinalIgnoreCase))
        {
            request.Shift = "Morning";
        }
        else if (string.Equals(
            request.Shift?.Trim(),
            "Evening",
            StringComparison.OrdinalIgnoreCase))
        {
            request.Shift = "Evening";
        }
        else
        {
            return MilkCollectionCreationResult.InvalidRequest;
        }

        // Step 3: Validate milk quantity.
        if (request.Liters <= 0 ||
            request.Liters > 999999.99m)
        {
            return MilkCollectionCreationResult.InvalidRequest;
        }

        // Step 4: Validate required milk quality readings.
        if (request.FatPercent < 0 ||
            request.FatPercent > 100 ||
            request.SNFPercent < 0 ||
            request.SNFPercent > 100)
        {
            return MilkCollectionCreationResult.InvalidRequest;
        }

        // Step 5: Validate optional readings.
        if ((request.CLR.HasValue && request.CLR < 0) ||
            (request.MilkDensityGPerMl.HasValue &&
             request.MilkDensityGPerMl <= 0) ||
            (request.ProteinPercent.HasValue &&
             (request.ProteinPercent < 0 || request.ProteinPercent > 100)) ||
            (request.LactosePercent.HasValue &&
             (request.LactosePercent < 0 || request.LactosePercent > 100)) ||
            (request.AddedWaterPercent.HasValue &&
             (request.AddedWaterPercent < 0 || request.AddedWaterPercent > 100)) ||
            (request.MilkTemperatureCelsius.HasValue &&
             (request.MilkTemperatureCelsius < -273.15m ||
              request.MilkTemperatureCelsius > 999.99m)))
        {
            return MilkCollectionCreationResult.InvalidRequest;
        }

        // Step 6: Save the milk collection.
        return await _milkCollectionRepository.CreateAsync(
            collectorAppUserId,
            request,
            cancellationToken);
    }


    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetFarmerHistoryForAdminAsync(int farmerId, CancellationToken cancellationToken = default)
    {
        // Validate FarmerId.
        if (farmerId <= 0)
        {
            throw new ArgumentException("Valid FarmerId is required.");
        }

        // Retrieve Farmer history.
        return await _milkCollectionRepository.GetFarmerHistoryForAdminAsync(
            farmerId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyMilkHistoryAsync(int farmerAppUserId, CancellationToken cancellationToken = default)
    {
        // Validate logged-in Farmer account ID.
        if (farmerAppUserId <= 0)
        {
            throw new ArgumentException("Valid Farmer account ID is required.");
        }

        // Retrieve only the logged-in Farmer's history.
        return await _milkCollectionRepository.GetMyMilkHistoryAsync(
            farmerAppUserId,
            cancellationToken);
    }

}
