using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO.IsolatedStorage;
using System.Text;

namespace DairyFarm.Infrastructure.Repositories;

public class UserAccountRepository : IUserAccountRepository
{

    private readonly DairyFarmDbContext _context;


    public UserAccountRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<UserAccountCreationResult> CreateUserAccountAsync(int personId, string passwordHash, string roleName, int assignedByAppUserId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var assigningUser = await _context.AppUsers.AsNoTracking().
            SingleOrDefaultAsync(user => user.AppUserId == assignedByAppUserId && user.IsActive, cancellationToken);

        if (assigningUser == null)
        {
            return UserAccountCreationResult.AssigningUserNotFound;
        }

        bool isAdmin = await _context.AppUserRoles.AnyAsync(
            userRole => userRole.AppUserId == assignedByAppUserId && userRole.Role.RoleName == "Admin", cancellationToken);

        if (!isAdmin)
        {
            return UserAccountCreationResult.AssigningUserNotAdmin;
        }


        bool personExists = await _context.People.AnyAsync(person => person.PersonId == personId, cancellationToken);

        if (!personExists)
        {
            return UserAccountCreationResult.PersonNotFound;
        }

        bool accountExists = await _context.AppUsers.AnyAsync(user => user.PersonId == personId, cancellationToken);

        if (accountExists)
        {
            return UserAccountCreationResult.PersonAlreadyHasAccount;
        }

        string normaliseRoleName = roleName.Trim();

        var role = await _context.Roles.SingleOrDefaultAsync(item => item.RoleName == normaliseRoleName, cancellationToken);

        if (role == null)
        {
            return UserAccountCreationResult.RoleNotFound;
        }
        DateTime now = DateTime.UtcNow;

        var appUser = new AppUser
        {
            PersonId = personId,
            PasswordHash = passwordHash,
            SecurityStamp = Guid.NewGuid(),
            IsActive = true,
            MustChangePassword = true,
            FailedLoginCount = 0,
            CreatedAtUtc = now

        };
        _context.AppUsers.Add(appUser);
        await _context.SaveChangesAsync(cancellationToken);

        var appUserRole = new AppUserRole
        {
            AppUserId = appUser.AppUserId,
            RoleId = role.RoleId,
            AssignedByAppUserId = assignedByAppUserId,
            AssignedAtUtc = now
        };

        _context.AppUserRoles.Add(appUserRole);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return UserAccountCreationResult.Created;


    }
}
