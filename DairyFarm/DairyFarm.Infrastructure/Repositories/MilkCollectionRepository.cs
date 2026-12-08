
using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Infrastructure.Repositories;

public class MilkCollectionRepository : IMilkCollectionRepository
{
    private readonly DairyFarmDbContext _context;

    public MilkCollectionRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<MilkCollectionCreationResult> CreateAsync(int collectorAppUserId, CreateMilkCollectionRequest request, CancellationToken cancellationToken = default)
    {
        // Step 1: Normalize and validate shift.
        string shift = request.Shift.Trim();

        if (shift.Equals("Morning", StringComparison.OrdinalIgnoreCase))
        {
            shift = "Morning";
        }
        else if (shift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            shift = "Evening";
        }
        else
        {
            throw new ArgumentException(
                "Shift must be Morning or Evening.");
        }

        // Step 2: Find the logged-in Collector account.
        var appUser = await _context.AppUsers.AsNoTracking().SingleOrDefaultAsync(u => u.AppUserId == collectorAppUserId, cancellationToken);

        if (appUser == null)
            return MilkCollectionCreationResult.CollectorAccountNotFound;

        if (!appUser.IsActive)
            return MilkCollectionCreationResult.CollectorAccountInactive;

        // Step 3: Find the Collector business profile.
        var collector = await _context.Collectors.AsNoTracking().SingleOrDefaultAsync(c => c.PersonId == appUser.PersonId, cancellationToken);

        if (collector == null)
            return MilkCollectionCreationResult.CollectorProfileNotFound;

        if (!collector.IsActive)
            return MilkCollectionCreationResult.CollectorProfileInactive;

        // Step 4: Find the Farmer.
        var farmer = await _context.Farmers.AsNoTracking().SingleOrDefaultAsync(f => f.FarmerId == request.FarmerId, cancellationToken);

        if (farmer == null)
            return MilkCollectionCreationResult.FarmerNotFound;

        if (!farmer.IsActive)
            return MilkCollectionCreationResult.FarmerInactive;

        // Step 5: Verify Farmer-Collector shift assignment.
        bool hasAssignment = await _context.FarmerCollectorAssignments
            .AnyAsync(
                a => a.FarmerId == farmer.FarmerId &&
                     a.CollectorId == collector.CollectorId &&
                     a.Shift == shift &&
                     a.IsActive,
                cancellationToken);

        if (!hasAssignment)
        {
            return MilkCollectionCreationResult.FarmerNotAssignedForSelectedShift;
        }

        // Step 6: Get today's date in India.
        DateTime nowUtc = DateTime.UtcNow;

        TimeZoneInfo indiaTimeZone;

        try
        {
            indiaTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        }
        catch (TimeZoneNotFoundException)
        {
            indiaTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        }

        DateTime indiaTime =
            TimeZoneInfo.ConvertTimeFromUtc(nowUtc, indiaTimeZone);

        DateOnly collectionDate = DateOnly.FromDateTime(indiaTime);

        // Step 7: Check for duplicate milk entry.
        bool duplicateExists = await _context.MilkCollections
            .AnyAsync(
                m => m.FarmerId == farmer.FarmerId &&
                     m.CollectionDate == collectionDate &&
                     m.Shift == shift,
                cancellationToken);

        if (duplicateExists)
            return MilkCollectionCreationResult.DuplicateEntry;

        // Step 8: Create milk collection record.
        var milkCollection = new MilkCollection
        {
            FarmerId = farmer.FarmerId,
            CollectorId = collector.CollectorId,
            Shift = shift,
            CollectionDate = collectionDate,

            Liters = request.Liters,

            FatPercent = request.FatPercent,
            SNFPercent = request.SNFPercent,
            CLR = request.CLR,
            MilkDensityGPerMl = request.MilkDensityGPerMl,
            ProteinPercent = request.ProteinPercent,
            LactosePercent = request.LactosePercent,
            AddedWaterPercent = request.AddedWaterPercent,
            MilkTemperatureCelsius = request.MilkTemperatureCelsius,

            CollectedAtUtc = nowUtc,
            CreatedAtUtc = nowUtc,

            CreatedByAppUserId = collectorAppUserId
        };

        _context.MilkCollections.Add(milkCollection);

        // Step 9: Save the entry.
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException &&
                  (sqlException.Number == 2601 ||
                   sqlException.Number == 2627))
        {
            // Unique index prevented a simultaneous duplicate.
            _context.Entry(milkCollection).State = EntityState.Detached;

            return MilkCollectionCreationResult.DuplicateEntry;
        }

        return MilkCollectionCreationResult.Created;
    }


    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>>
        GetFarmerHistoryForAdminAsync(
            int farmerId,
            CancellationToken cancellationToken = default)
    {
        // Step 1: Validate FarmerId.
        if (farmerId <= 0)
        {
            throw new ArgumentException("Valid FarmerId is required.");
        }

        // Step 2: Retrieve all milk records for this Farmer.
        return await _context.MilkCollections
            .AsNoTracking()
            .Where(m => m.FarmerId == farmerId)
            .OrderByDescending(m => m.CollectionDate)
            .ThenByDescending(m => m.CollectedAtUtc)
            .Select(m => new MilkCollectionHistoryResponse
            {
                MilkCollectionId = m.MilkCollectionId,

                FarmerId = m.FarmerId,
                FarmerCode = m.Farmer.FarmerCode,
                FarmerName = m.Farmer.Person.FullName,

                CollectorCode = m.Collector.CollectorCode,
                CollectorName = m.Collector.Person.FullName,

                Shift = m.Shift,
                CollectionDate = m.CollectionDate,

                Liters = m.Liters,

                FatPercent = m.FatPercent,
                SNFPercent = m.SNFPercent,
                CLR = m.CLR,
                MilkDensityGPerMl = m.MilkDensityGPerMl,
                ProteinPercent = m.ProteinPercent,
                LactosePercent = m.LactosePercent,
                AddedWaterPercent = m.AddedWaterPercent,
                MilkTemperatureCelsius = m.MilkTemperatureCelsius,

                CollectedAtUtc = m.CollectedAtUtc,
                CreatedAtUtc = m.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }



    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyMilkHistoryAsync(int farmerAppUserId, CancellationToken cancellationToken = default)
    {
        // Step 1: Find the logged-in Farmer's PersonId.
        int? personId = await _context.AppUsers
            .AsNoTracking()
            .Where(u => u.AppUserId == farmerAppUserId && u.IsActive)
            .Select(u => (int?)u.PersonId)
            .SingleOrDefaultAsync(cancellationToken);

        if (personId == null)
        {
            return Array.Empty<MilkCollectionHistoryResponse>();
        }

        // Step 2: Find the Farmer profile connected to this Person.
        int? farmerId = await _context.Farmers
            .AsNoTracking()
            .Where(f => f.PersonId == personId.Value)
            .Select(f => (int?)f.FarmerId)
            .SingleOrDefaultAsync(cancellationToken);

        if (farmerId == null)
        {
            return Array.Empty<MilkCollectionHistoryResponse>();
        }

        // Step 3: Retrieve only this Farmer's milk records.
        return await _context.MilkCollections
            .AsNoTracking()
            .Where(m => m.FarmerId == farmerId.Value)
            .OrderByDescending(m => m.CollectionDate)
            .ThenByDescending(m => m.CollectedAtUtc)
            .Select(m => new MilkCollectionHistoryResponse
            {
                MilkCollectionId = m.MilkCollectionId,

                FarmerId = m.FarmerId,
                FarmerCode = m.Farmer.FarmerCode,
                FarmerName = m.Farmer.Person.FullName,

                CollectorCode = m.Collector.CollectorCode,
                CollectorName = m.Collector.Person.FullName,

                Shift = m.Shift,
                CollectionDate = m.CollectionDate,

                Liters = m.Liters,

                FatPercent = m.FatPercent,
                SNFPercent = m.SNFPercent,
                CLR = m.CLR,
                MilkDensityGPerMl = m.MilkDensityGPerMl,
                ProteinPercent = m.ProteinPercent,
                LactosePercent = m.LactosePercent,
                AddedWaterPercent = m.AddedWaterPercent,
                MilkTemperatureCelsius = m.MilkTemperatureCelsius,

                CollectedAtUtc = m.CollectedAtUtc,
                CreatedAtUtc = m.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

}
