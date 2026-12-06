
using System.Data;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Infrastructure.Repositories;

public class CollectorRepository : ICollectorRepository
{
    private readonly DairyFarmDbContext _context;

    public CollectorRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<CollectorCreationResult> CreateAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        // Step 1: Check whether Person exists.
        bool personExists = await _context.People.AnyAsync(p => p.PersonId == personId, cancellationToken);

        if (!personExists)
            return CollectorCreationResult.PersonNotFound;

        // Step 2: Check whether Collector profile already exists.
        bool collectorExists = await _context.Collectors.AnyAsync(c => c.PersonId == personId, cancellationToken);

        if (collectorExists)
            return CollectorCreationResult.CollectorAlreadyExists;

        // Step 3: Find the person's login account.
        var appUser = await _context.AppUsers
            .Include(u => u.AppUserRoleAppUsers)
            .ThenInclude(ur => ur.Role)
            .SingleOrDefaultAsync(u => u.PersonId == personId, cancellationToken);

        if (appUser == null)
            return CollectorCreationResult.UserAccountNotFound;

        if (!appUser.IsActive)
            return CollectorCreationResult.UserAccountInactive;

        // Step 4: Verify Collector role.
        bool hasCollectorRole = appUser.AppUserRoleAppUsers.Any(ur => ur.Role.RoleName == "Collector");

        if (!hasCollectorRole)
            return CollectorCreationResult.UserDoesNotHaveCollectorRole;

        // Step 5: Generate the next CollectorCode.
        var existingCodes = await _context.Collectors.Select(c => c.CollectorCode).ToListAsync(cancellationToken);

        int highestNumber = existingCodes
            .Select(code =>
                code.StartsWith("COL-", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(code.AsSpan(4), out int number)
                    ? number
                    : 0)
            .DefaultIfEmpty(0)
            .Max();

        if (highestNumber == int.MaxValue)
            throw new InvalidOperationException(
                "Collector code sequence has reached its maximum value.");

        string collectorCode = $"COL-{highestNumber + 1:D6}";

        // Step 6: Create Collector profile.
        DateTime now = DateTime.UtcNow;

        var collector = new Collector
        {
            PersonId = personId,
            CollectorCode = collectorCode,
            IsActive = true,
            JoinedAtUtc = now,
            CreatedAtUtc = now
        };

        _context.Collectors.Add(collector);

        // Step 7: Save and commit.
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return CollectorCreationResult.Created;
    }
}
