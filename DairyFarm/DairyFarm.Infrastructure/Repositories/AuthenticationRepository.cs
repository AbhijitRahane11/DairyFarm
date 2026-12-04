using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Infrastructure.Repositories;

public class AuthenticationRepository : IAuthenticationRepository
{
    private readonly DairyFarmDbContext _context;
    public AuthenticationRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<LoginUserRecord?> GetUserForLoginAsync(string normalizedLoginIdentifier, CancellationToken cancellationToken = default)
    {
        string loginIdentifier = normalizedLoginIdentifier.Trim();

        bool isEmail = loginIdentifier.Contains("@");

        var appUser = await _context.AppUsers.AsNoTracking()
            .Include(user => user.Person)
            .Include(user => user.AppUserRoleAppUsers)
            .ThenInclude(userRole => userRole.Role)
            .SingleOrDefaultAsync(user => isEmail ? user.Person.EmailAddress == loginIdentifier : user.Person.MobileNumber == loginIdentifier, cancellationToken);
        if (appUser == null)
            return null;

        return new LoginUserRecord
        {
            AppUserId = appUser.AppUserId,

            SecurityStamp = appUser.SecurityStamp,

            PersonId = appUser.PersonId,

            FullName = appUser.Person.FullName,

            MobileNumber = appUser.Person.MobileNumber,

            EmailAddress = appUser.Person.EmailAddress,

            PasswordHash = appUser.PasswordHash,

            IsActive = appUser.IsActive,

            MustChangePassword = appUser.MustChangePassword,

            FailedLoginCount = appUser.FailedLoginCount,

            LockedUntilUtc = appUser.LockedUntilUtc,

            Roles = appUser.AppUserRoleAppUsers
            .Select(userRole => userRole.Role.RoleName)
            .Distinct().ToList()
        };
    }
    public async Task<int> RecordFailedLoginAsync(int appUserId, int maxFailedLoginAttempts, DateTime lockoutUntilUtc, CancellationToken cancellationToken = default)
    {
        await _context.AppUsers.Where(user => user.AppUserId == appUserId)
            .ExecuteUpdateAsync(setter => setter
                                        .SetProperty(user => user.FailedLoginCount, user => user.FailedLoginCount + 1)
                                        .SetProperty(user => user.LockedUntilUtc, user => user.FailedLoginCount + 1 >= maxFailedLoginAttempts ? lockoutUntilUtc : user.LockedUntilUtc), cancellationToken);

        return await _context.AppUsers
            .Where(user => user.AppUserId == appUserId)
            .Select(user => user.FailedLoginCount)
            .SingleOrDefaultAsync(cancellationToken);
    }


    public async Task<bool> RecordSuccessfulLoginAsync(int appUserId, DateTime loginAtUtc, CancellationToken cancellationToken = default)
    {
        int updateRows = await _context.AppUsers
            .Where(user => user.AppUserId == appUserId)
            .ExecuteUpdateAsync(setter => setter
            .SetProperty(user => user.FailedLoginCount, 0)
            .SetProperty(user => user.LockedUntilUtc, (DateTime?)null)
            .SetProperty(user => user.LastLoginAtUtc, loginAtUtc), cancellationToken);
        return updateRows > 0;
    }

    public async Task<bool> UpdatePasswordHashAsync(int appUserId, string newPasswordHash, CancellationToken cancellationToken = default)
    {
        int updateRow = await _context.AppUsers
                                     .Where(user => user.AppUserId == appUserId)
                                     .ExecuteUpdateAsync(setter => setter.SetProperty(user => user.PasswordHash, newPasswordHash), cancellationToken);
        return updateRow > 0;
    }
}