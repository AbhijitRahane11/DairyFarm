
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;

namespace DairyFarm.Application.Services;

public class AdminBootstrapService : IAdminBootstrapService
{
    private readonly IAdminBootstrapRepository _adminBootstrapRepository;
    private readonly IPasswordHashService _passwordHashService;

    public AdminBootstrapService(IAdminBootstrapRepository adminBootstrapRepository, IPasswordHashService passwordHashService)
    {
        _adminBootstrapRepository = adminBootstrapRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<BootstrapAdminCreationResult> CreateInitialAdminAsync(BootstrapAdminRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Step 1: Validate PersonId.
        if (request.PersonId <= 0)
        {
            throw new ArgumentException("Valid PersonId is required.");
        }

        // Step 2: Validate initial password.
        if (string.IsNullOrWhiteSpace(request.InitialPassword) || request.InitialPassword.Length < 12)
        {
            throw new ArgumentException("Initial password must contain at least 12 characters.");
        }

        // Step 3: Generate secure password hash.
        string passwordHash = _passwordHashService.HashPassword(request.InitialPassword);

        // Step 4: Create the initial Admin account.
        return await _adminBootstrapRepository.CreateInitialAdminAsync(request.PersonId, passwordHash, cancellationToken);
    }
}
