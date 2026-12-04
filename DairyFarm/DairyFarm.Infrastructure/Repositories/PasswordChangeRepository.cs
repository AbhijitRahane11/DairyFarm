using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Infrastructure.Repositories;

public class PasswordChangeRepository : IPasswordChangeRepository
{

    private readonly DairyFarmDbContext _context;

    public PasswordChangeRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<PasswordChangeUserRecord?> GetUserForPasswordChangeAsync(int appUserId, CancellationToken cancellationToken = default)
    {
        return await _context.AppUsers.AsNoTracking()
            .Where(user => user.AppUserId == appUserId)
           .Select(user => new PasswordChangeUserRecord
           {
               AppUserId = user.AppUserId,
               PasswordHash = user.PasswordHash,
               IsActive = user.IsActive,
               MustChangePassword = user.MustChangePassword,
           })
           .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdatePasswordAsync(int appUserId, string newPasswordHash, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        DateTime now = DateTime.UtcNow;
        Guid newSecurityStamp = Guid.NewGuid();

        int updatedRows = await _context.AppUsers
                            .Where(user => user.AppUserId == appUserId && user.IsActive)
                            .ExecuteUpdateAsync(setter => setter
                            .SetProperty(user => user.PasswordHash, newPasswordHash)
                            .SetProperty(user => user.MustChangePassword, false)
                            .SetProperty(user => user.SecurityStamp, newSecurityStamp)
                            .SetProperty(user => user.UpdatedAtUtc, now), cancellationToken);
        if (updatedRows == 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        await _context.UserSessions
            .Where(session => session.AppUserId == appUserId && session.RevokedAtUtc == null)
            .ExecuteUpdateAsync(setter => setter.SetProperty(session => session.RevokedAtUtc, now), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;


    }
}
