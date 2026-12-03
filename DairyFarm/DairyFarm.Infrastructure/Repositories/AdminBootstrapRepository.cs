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

namespace DairyFarm.Infrastructure.Repositories
{
    public class AdminBootstrapRepository : IAdminBootstrapRepository
    {

        private readonly DairyFarmDbContext _context;

        public AdminBootstrapRepository(DairyFarmDbContext context)
        {
            _context = context;
        }

        public async Task<BootstrapAdminCreationResult> CreateInitialAdminAsync(int personId, string passwordHash, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            bool personExists = await _context.People.AnyAsync(p => p.PersonId == personId, cancellationToken);
            if (!personExists)
            {
                return BootstrapAdminCreationResult.PersonNotFound;
            }

            bool personHasAccount = await _context.AppUsers.AnyAsync(u => u.PersonId == personId, cancellationToken);
            if (personHasAccount)
            {
                return BootstrapAdminCreationResult.PersonAlreadyHasAccount;
            }

            bool bootstrapCompleted = await _context.AppUsers.AnyAsync(cancellationToken);
            if (bootstrapCompleted)
            {
                return BootstrapAdminCreationResult.BootstrapAlreadyCompleted;
            }

            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin", cancellationToken);

            if (adminRole == null)
            {
                return BootstrapAdminCreationResult.AdminRoleNotFound;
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
                RoleId = adminRole.RoleId,
                AssignedByAppUserId = null,
                AssignedAtUtc = now
            };

            _context.AppUserRoles.Add(appUserRole);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return BootstrapAdminCreationResult.Created;
        }
    }
}
