using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Services;

public class UserAccountService : IUserAccountService
{

    private readonly IUserAccountRepository _userAccountRepository;
    private readonly IPasswordHashService _passwordHashService;

    public UserAccountService(IUserAccountRepository userAccountRepository, IPasswordHashService passwordHashService)
    {
        _userAccountRepository = userAccountRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<UserAccountCreationResult> CreateUserAccountAsync(int assignedByAppUserId, CreateUserAccountRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (assignedByAppUserId < 0)
        {
            throw new ArgumentException("Valid Admin Id is required.");
        }


        if (request.PersonId <= 0)
        {
            throw new ArgumentException("Valid Person Id is required.");
        }


        if (string.IsNullOrWhiteSpace(request.InitialPassword) || request.InitialPassword.Length < 12 || request.InitialPassword.Length > 128)
        {
            throw new ArgumentException("Password must contain between 12 and 128 charecters.");
        }

        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new ArgumentException("Role Name is required.");
        }

        string roleName = request.RoleName.Trim();

        string[] allowRoles = ["Admin", "Collector", "Farmer", "Customer"];

        string? validRole = allowRoles.FirstOrDefault(role => string.Equals(role, roleName, StringComparison.OrdinalIgnoreCase));

        if (validRole == null)
        {
            return UserAccountCreationResult.RoleNotFound;
        }

        string passwordHash = _passwordHashService.HashPassword(request.InitialPassword);

        return await _userAccountRepository.CreateUserAccountAsync(request.PersonId, passwordHash, validRole, assignedByAppUserId, cancellationToken);



    }
}
