using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;

namespace DairyFarm.Application.Services;

public class FarmerService : IFarmerService
{

    private readonly IFarmerRepository _farmerRepository;

    public FarmerService(IFarmerRepository farmerRepository)
    {
        _farmerRepository = farmerRepository;
    }

    public async Task<FarmerCreationResult> CreateOrAssignAsync(int collectorAppUserId, CreateFarmerRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (collectorAppUserId <= 0)
        {
            throw new ArgumentException("Valid collector account Id is required. ");

        }

        if (request.PersonId <= 0)
        {
            throw new ArgumentException("Valid Person id is required.");
        }


        if (string.IsNullOrWhiteSpace(request.Shift))
        {
            throw new ArgumentException("Collection shift is required.");
        }

        string shift = request.Shift.Trim();

        if (!shift.Equals("Morning", StringComparison.OrdinalIgnoreCase) && !shift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Shift must be morning or evening.");
        }

        return await _farmerRepository.CreateOrAssignAsync(request.PersonId, shift, collectorAppUserId, cancellationToken);

    }

    public async Task<IReadOnlyList<FarmerSearchResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return Array.Empty<FarmerSearchResponse>();
        }

        // Step 2: Remove unnecessary spaces.
        searchTerm = searchTerm.Trim();

        // Step 3: Search all active Farmers.
        return await _farmerRepository.SearchAsync(searchTerm, cancellationToken);
    }
    public async Task<IReadOnlyList<FarmerSearchResponse>> GetAssignedFarmersAsync(int collectorAppUserId, string shift, CancellationToken cancellationToken = default)
    {

        if (collectorAppUserId <= 0)
        {
            throw new ArgumentException("Valid collector id is required.");
        }

        if (string.IsNullOrWhiteSpace(shift))
        {
            throw new ArgumentException("Shift is required.");
        }


        shift = shift.Trim();
        if (!shift.Equals("Morning", StringComparison.OrdinalIgnoreCase) && !shift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Shift must be Morning or Evening");
        }
        return await _farmerRepository.GetAssignedFarmersAsync(collectorAppUserId, shift, cancellationToken);
    }

    public async Task<IReadOnlyList<AdminFarmerListResponse>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _farmerRepository.GetAllForAdminAsync(cancellationToken);
    }
}
