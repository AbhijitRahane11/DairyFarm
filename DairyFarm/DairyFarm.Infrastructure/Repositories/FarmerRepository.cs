
using System.Data;
using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Infrastructure.Repositories;

public class FarmerRepository : IFarmerRepository
{
    private readonly DairyFarmDbContext _context;

    public FarmerRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<FarmerCreationResult> CreateOrAssignAsync(int personId, string shift, int collectorAppUserId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        // Step 1: Validate the requested shift.
        string normalizedShift = shift.Trim();

        if (normalizedShift.Equals("Morning", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Morning";
        }
        else if (normalizedShift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Evening";
        }
        else
        {
            throw new ArgumentException("Shift must be Morning or Evening.");
        }

        // Step 2: Verify the logged-in Collector account.
        var collectorUser = await _context.AppUsers
            .Include(u => u.AppUserRoleAppUsers)
            .ThenInclude(ur => ur.Role)
            .SingleOrDefaultAsync(u => u.AppUserId == collectorAppUserId, cancellationToken);

        if (collectorUser == null)
            return FarmerCreationResult.CollectorAccountNotFound;

        if (!collectorUser.IsActive)
            return FarmerCreationResult.CollectorAccountInactive;

        // Step 3: Verify Collector role.
        bool hasCollectorRole = collectorUser.AppUserRoleAppUsers
            .Any(ur => ur.Role.RoleName == "Collector");

        if (!hasCollectorRole)
            return FarmerCreationResult.CollectorRoleRequired;

        // Step 4: Find the Collector business profile.
        var collector = await _context.Collectors
            .SingleOrDefaultAsync(c => c.PersonId == collectorUser.PersonId, cancellationToken);

        if (collector == null)
            return FarmerCreationResult.CollectorProfileNotFound;

        if (!collector.IsActive)
            return FarmerCreationResult.CollectorProfileInactive;

        // Step 5: Check whether the Person exists.
        bool personExists = await _context.People
            .AnyAsync(p => p.PersonId == personId, cancellationToken);

        if (!personExists)
            return FarmerCreationResult.PersonNotFound;

        // Step 6: Find an existing Farmer profile.
        var farmer = await _context.Farmers.SingleOrDefaultAsync(f => f.PersonId == personId, cancellationToken);

        bool isNewFarmer = farmer == null;

        if (farmer != null && !farmer.IsActive)
            return FarmerCreationResult.FarmerInactive;

        // Step 7: Generate a Farmer profile if one doesn't exist.
        DateTime now = DateTime.UtcNow;

        if (farmer == null)
        {
            var existingCodes = await _context.Farmers.Select(f => f.FarmerCode).ToListAsync(cancellationToken);

            int highestNumber = existingCodes
                .Select(code =>
                    code.StartsWith(
                        "FARM-",
                        StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(code.AsSpan(5), out int number)
                        ? number
                        : 0)
                .DefaultIfEmpty(0)
                .Max();

            if (highestNumber == int.MaxValue)
            {
                throw new InvalidOperationException("Farmer code sequence has reached its maximum value.");
            }

            farmer = new Farmer
            {
                PersonId = personId,
                FarmerCode = $"FARM-{highestNumber + 1:D6}",
                IsActive = true,
                JoinedAtUtc = now,
                CreatedByAppUserId = collectorAppUserId,
                CreatedAtUtc = now
            };

            _context.Farmers.Add(farmer);

            await _context.SaveChangesAsync(cancellationToken);
        }

        // Step 8: Check whether this shift is already assigned.
        bool assignmentExists = await _context.FarmerCollectorAssignments
            .AnyAsync(
                a => a.FarmerId == farmer.FarmerId &&
                     a.Shift == normalizedShift &&
                     a.IsActive,
                cancellationToken);

        if (assignmentExists)
        {
            return FarmerCreationResult.ShiftAlreadyAssigned;
        }

        // Step 9: Create the Collector- Farmer assignment.
        var assignment = new FarmerCollectorAssignment
        {
            FarmerId = farmer.FarmerId,
            CollectorId = collector.CollectorId,
            Shift = normalizedShift,
            IsActive = true,
            AssignedAtUtc = now,
            AssignedByAppUserId = collectorAppUserId
        };

        _context.FarmerCollectorAssignments.Add(assignment);

        await _context.SaveChangesAsync(cancellationToken);

        // Step 10: Commit all changes together.
        await transaction.CommitAsync(cancellationToken);

        return isNewFarmer
            ? FarmerCreationResult.FarmerAndAssignmentCreated
            : FarmerCreationResult.ExistingFarmerAssigned;
    }


    public async Task<IReadOnlyList<FarmerSearchResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Array.Empty<FarmerSearchResponse>();


        searchTerm = searchTerm.Trim();

        bool isNumeric = int.TryParse(searchTerm, out int searchId);

        var query = _context.Farmers.AsNoTracking()
            .Where(f => f.IsActive && (
                    f.Person.FullName.Contains(searchTerm) ||
                    (f.Person.MobileNumber != null && f.Person.MobileNumber.Contains(searchTerm)) ||
                    (f.Person.EmailAddress != null && f.Person.EmailAddress.Contains(searchTerm)) ||
                    f.FarmerCode.Contains(searchTerm) ||
                    (isNumeric && (f.FarmerId == searchId) || f.PersonId == searchId)

                    ));


        return await query.OrderBy(f => f.Person.FullName)
            .Take(20)
            .Select(f => new FarmerSearchResponse
            {
                FarmerId = f.FarmerId,
                PersonId = f.PersonId,
                FarmerCode = f.FarmerCode,
                FullName = f.Person.FullName,
                MobileNumber = f.Person.MobileNumber,
                EmailAddress = f.Person.EmailAddress,
                IsActive = f.IsActive,
            }).ToListAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<FarmerSearchResponse>> GetAssignedFarmersAsync(int collectorAppUserId, string shift, CancellationToken cancellationToken = default)
    {
        if (collectorAppUserId <= 0)
        {
            throw new ArgumentException("Valid Collector id is required.");
        }

        string normalizedShift = shift.Trim();

        if (normalizedShift.Equals("Morning", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Morning";
        }
        else if (normalizedShift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Evening";

        }
        else
        {
            throw new ArgumentException("Shift must be Morning or Evening.");
        }


        int collectorPersonId = await _context.AppUsers.AsNoTracking()
            .Where(u => u.AppUserId == collectorAppUserId && u.IsActive)
            .Select(u => u.PersonId)
            .SingleOrDefaultAsync(cancellationToken);

        if (collectorPersonId <= 0)
        {
            return Array.Empty<FarmerSearchResponse>();
        }

        int collectorId = await _context.Collectors.AsNoTracking()
            .Where(c => c.PersonId == collectorPersonId && c.IsActive)
            .Select(c => c.CollectorId)
            .SingleOrDefaultAsync(cancellationToken);

        if (collectorId <= 0)
        {
            return Array.Empty<FarmerSearchResponse>();
        }

        return await _context.FarmerCollectorAssignments.AsNoTracking()
            .Where(a => a.CollectorId == collectorId && a.Shift == normalizedShift && a.IsActive && a.Farmer.IsActive)
            .OrderBy(a => a.Farmer.Person.FullName)
            .Select(a => new FarmerSearchResponse
            {
                FarmerId = a.Farmer.FarmerId,
                PersonId = a.Farmer.PersonId,
                FarmerCode = a.Farmer.FarmerCode,
                FullName = a.Farmer.Person.FullName,
                MobileNumber = a.Farmer.Person.MobileNumber,
                EmailAddress = a.Farmer.Person.EmailAddress,
                IsActive = a.Farmer.IsActive
            }).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminFarmerListResponse>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        var farmers = await _context.Farmers.AsNoTracking()
            .OrderBy(f => f.Person.FullName)
            .Select(f => new AdminFarmerListResponse
            {
                FarmerId = f.FarmerId,
                PersonId = f.PersonId,
                FarmerCode = f.FarmerCode,
                FullName = f.Person.FullName,
                MobileNumber = f.Person.MobileNumber,
                EmailAddress = f.Person.EmailAddress,
                IsActive = f.IsActive,
                Assignments = new List<FarmerAssignmentResponse>()


            }).ToListAsync(cancellationToken);


        var assignments = await _context.FarmerCollectorAssignments.AsNoTracking()
            .Select(a => new
            {
                a.FarmerId,
                Assignment = new FarmerAssignmentResponse
                {
                    AssignmentId = a.AssignmentId,
                    CollectorId = a.CollectorId,
                    CollectorCode = a.Collector.CollectorCode,
                    CollectorName = a.Collector.Person.FullName,
                    Shift = a.Shift,
                    IsActive = a.IsActive,
                    AssignedAtUtc = a.AssignedAtUtc,

                }
            }).ToListAsync(cancellationToken);

        var assignmentsByFarmer = assignments.GroupBy(a => a.FarmerId)
            .ToDictionary(group => group.Key, group => group
            .Select(a => a.Assignment)
            .ToList());

        foreach (var farmer in farmers)
        {
            if (assignmentsByFarmer.TryGetValue(
                farmer.FarmerId,
                out var farmerAssignments))
            {
                farmer.Assignments = farmerAssignments;
            }
        }
        return farmers;
    }
}
