
using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Xml;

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

        //// Step 5: Verify Farmer-Collector shift assignment.
        //bool hasAssignment = await _context.FarmerCollectorAssignments
        //    .AnyAsync(
        //        a => a.FarmerId == farmer.FarmerId &&
        //             a.CollectorId == collector.CollectorId &&
        //             a.Shift == shift &&
        //             a.IsActive,
        //        cancellationToken);

        //if (!hasAssignment)
        //{
        //    return MilkCollectionCreationResult.FarmerNotAssignedForSelectedShift;
        //}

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


        // Step 7.5: Read Collector editing duration from Azure SQL.
        var editWindowSetting = await _context.ApplicationSettings
            .AsNoTracking()
            .SingleOrDefaultAsync(
                s => s.SettingKey ==
                     "MilkCollection.CollectorEditWindowMinutes"
                     && s.IsActive,
                cancellationToken);

        if (editWindowSetting == null)
        {
            throw new InvalidOperationException(
                "Collector editing duration setting is missing or inactive.");
        }

        // Validate the stored setting.
        if (!string.Equals(
                editWindowSetting.DataType,
                "Integer",
                StringComparison.OrdinalIgnoreCase) ||
            !int.TryParse(
                editWindowSetting.SettingValue,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int editWindowMinutes) ||
            editWindowMinutes < 0)
        {
            throw new InvalidOperationException(
                "Collector editing duration setting is invalid.");
        }

        // Step 7.6: Calculate the editing deadline.
        DateTime collectorEditExpiresAtUtc;

        try
        {
            collectorEditExpiresAtUtc = nowUtc.AddMinutes(editWindowMinutes);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new InvalidOperationException(
                "Collector editing duration is outside the supported date range.",
                exception);
        }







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

            CreatedByAppUserId = collectorAppUserId,
            CollectorEditWindowMinutesAtCreation = editWindowMinutes,

            CollectorEditExpiresAtUtc = collectorEditExpiresAtUtc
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


    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetFarmerHistoryForAdminAsync(int farmerId, CancellationToken cancellationToken = default)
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


    public async Task<MilkCollectionUpdateResult> UpdateAsync(int milkCollectionId, UpdateMilkCollectionRequest request, int appUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        // Step 1: Validate request.
        if (milkCollectionId <= 0 || appUserId <= 0 || request == null)
        {
            return MilkCollectionUpdateResult.InvalidRequest;
        }

        // Step 2: Find the logged-in account and its roles.
        var appUser = await _context.AppUsers.Include(u => u.AppUserRoleAppUsers).ThenInclude(ur => ur.Role).SingleOrDefaultAsync(u => u.AppUserId == appUserId, cancellationToken);

        if (appUser == null)
            return MilkCollectionUpdateResult.UserAccountNotFound;

        if (!appUser.IsActive)
            return MilkCollectionUpdateResult.UserAccountInactive;

        // Step 3: Verify the actual database role.
        string requiredRole = isAdmin ? "Admin" : "Collector";

        bool hasRequiredRole = appUser.AppUserRoleAppUsers.Any(ur => ur.Role.RoleName == requiredRole);

        if (!hasRequiredRole)
            return MilkCollectionUpdateResult.UserRoleNotAllowed;

        // Step 4: Find the milk collection entry.
        var entry = await _context.MilkCollections.SingleOrDefaultAsync(m => m.MilkCollectionId == milkCollectionId, cancellationToken);

        if (entry == null)
            return MilkCollectionUpdateResult.EntryNotFound;

        DateTime nowUtc = DateTime.UtcNow;

        // Step 5: Check Collector editing permissions.
        if (!isAdmin)
        {
            // Only the original Collector can edit.
            if (entry.CreatedByAppUserId != appUserId)
            {
                return MilkCollectionUpdateResult.NotEntryCreator;
            }

            // Existing entries without a configured deadline are locked.
            if (!entry.CollectorEditExpiresAtUtc.HasValue || !entry.CollectorEditWindowMinutesAtCreation.HasValue)
            {
                return MilkCollectionUpdateResult.EditingWindowNotConfigured;
            }

            // Check the deadline configured by Admin.
            if (nowUtc > entry.CollectorEditExpiresAtUtc.Value)
            {
                return MilkCollectionUpdateResult.EditingWindowExpired;
            }
        }

        // Step 6: Update milk quantity.
        entry.Liters = request.Liters;

        // Step 7: Update milk quality readings.
        entry.FatPercent = request.FatPercent;
        entry.SNFPercent = request.SNFPercent;
        entry.CLR = request.CLR;
        entry.MilkDensityGPerMl = request.MilkDensityGPerMl;
        entry.ProteinPercent = request.ProteinPercent;
        entry.LactosePercent = request.LactosePercent;
        entry.AddedWaterPercent = request.AddedWaterPercent;
        entry.MilkTemperatureCelsius = request.MilkTemperatureCelsius;

        // Step 8: Record who updated the entry.
        entry.UpdatedByAppUserId = appUserId;
        entry.UpdatedAtUtc = nowUtc;

        // Step 9: Save changes.
        await _context.SaveChangesAsync(cancellationToken);

        return MilkCollectionUpdateResult.Updated;
    }


    public async Task<IReadOnlyList<CollectorMilkCollectionResponse>> GetMyDailyCollectionsAsync(int collectorAppUserId, DateOnly collectionDate, string shift, CancellationToken cancellationToken = default)
    {
        // Step 1: Validate request.
        if (collectorAppUserId <= 0 || string.IsNullOrWhiteSpace(shift))
        {
            return Array.Empty<CollectorMilkCollectionResponse>();
        }

        // Step 2: Normalize shift.
        string normalizedShift;

        if (shift.Equals("Morning", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Morning";
        }
        else if (shift.Equals("Evening", StringComparison.OrdinalIgnoreCase))
        {
            normalizedShift = "Evening";
        }
        else
        {
            return Array.Empty<CollectorMilkCollectionResponse>();
        }

        // Step 3: Identify the logged-in Collector.
        int? collectorId = await (
            from user in _context.AppUsers.AsNoTracking()
            join collector in _context.Collectors.AsNoTracking()
                on user.PersonId equals collector.PersonId
            where user.AppUserId == collectorAppUserId
                  && user.IsActive
                  && collector.IsActive
            select (int?)collector.CollectorId
        ).SingleOrDefaultAsync(cancellationToken);

        if (collectorId == null)
        {
            return Array.Empty<CollectorMilkCollectionResponse>();
        }

        // Step 4: Get actual milk collections for this Collector.
        DateTime nowUtc = DateTime.UtcNow;

        var collections = await _context.MilkCollections
            .AsNoTracking()
            .Where(m =>
                m.CollectorId == collectorId.Value &&
                m.CollectionDate == collectionDate &&
                m.Shift == normalizedShift)
            .OrderBy(m => m.CreatedAtUtc)
            .ThenBy(m => m.MilkCollectionId)
            .Select(m => new CollectorMilkCollectionResponse
            {
                MilkCollectionId = m.MilkCollectionId,

                FarmerId = m.FarmerId,
                FarmerCode = m.Farmer.FarmerCode,
                FarmerName = m.Farmer.Person.FullName,
                MobileNumber = m.Farmer.Person.MobileNumber,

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
                CreatedAtUtc = m.CreatedAtUtc,

                CollectorEditExpiresAtUtc =
                    m.CollectorEditExpiresAtUtc,

                // Informational only. Update API enforces permission.
                CanEdit =
                    m.CreatedByAppUserId == collectorAppUserId &&
                    m.CollectorEditExpiresAtUtc != null &&
                    m.CollectorEditExpiresAtUtc >= nowUtc
            })
            .ToListAsync(cancellationToken);

        // Step 5: Generate daily display numbers.
        // These numbers are not database IDs.
        for (int i = 0; i < collections.Count; i++)
        {
            collections[i].DailyEntryNumber = i + 1;
        }

        return collections;
    }



    public async Task<IReadOnlyList<MilkCollectionHistoryResponse>> GetMyFarmerHistoryAsync(int collectorAppUserId, int farmerId, CancellationToken cancellationToken = default)
    {
        // Step 1: Validate IDs.
        if (collectorAppUserId <= 0 || farmerId <= 0)
        {
            return Array.Empty<MilkCollectionHistoryResponse>();
        }

        // Step 2: Identify the logged-in active Collector.
        int? collectorId = await (
            from user in _context.AppUsers.AsNoTracking()
            join collector in _context.Collectors.AsNoTracking()
                on user.PersonId equals collector.PersonId
            where user.AppUserId == collectorAppUserId
                  && user.IsActive
                  && collector.IsActive
            select (int?)collector.CollectorId
        ).SingleOrDefaultAsync(cancellationToken);

        if (collectorId == null)
        {
            return Array.Empty<MilkCollectionHistoryResponse>();
        }

        // Step 3: Retrieve only this Collector's entries
        // for the selected Farmer.
        return await _context.MilkCollections
            .AsNoTracking()
            .Where(m =>
                m.CollectorId == collectorId.Value &&
                m.FarmerId == farmerId)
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



    public async Task<AdminMilkCollectionReportResponse> GetAdminReportAsync(AdminMilkCollectionReportRequest request, CancellationToken cancellationToken = default)
    {
        // Step 1: Read pagination settings from database.

        string[] settingKeys = { "AdminReport.DefaultPageSize", "AdminReport.MaximumPageSize" };

        var settings = await _context.ApplicationSettings.AsNoTracking()
            .Where(s => settingKeys.Contains(s.SettingKey) && s.IsActive)
            .Select(s => new { s.SettingKey, s.SettingValue, s.DataType }).ToListAsync(cancellationToken);

        var settingsDictionary = settings.ToDictionary(s => s.SettingKey, StringComparer.OrdinalIgnoreCase);

        int ReadIntegerSetting(string settingKey)
        {
            if (!settingsDictionary.TryGetValue(settingKey, out var setting)
                || !string.Equals(setting.DataType, "Integer", StringComparison.OrdinalIgnoreCase)
                || !int.TryParse(setting.SettingValue, NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value <= 0)
            {
                throw new InvalidOperationException($"Application setting '{settingKey}' is missing or invalid.");
            }

            return value;
        }

        int defaultPageSize = ReadIntegerSetting("AdminReport.DefaultPageSize");

        int maximumPageSize = ReadIntegerSetting("AdminReport.MaximumPageSize");

        if (defaultPageSize > maximumPageSize)
        {
            throw new InvalidOperationException("Default report page size cannot exceed maximum page size.");
        }

        // Step 2: Resolve requested page size.

        int pageSize = request.PageSize ?? defaultPageSize;

        if (pageSize > maximumPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(request.PageSize), $"PageSize cannot exceed the configured maximum of {maximumPageSize}.");
        }

        // Step 3: Build the filtered query.

        IQueryable<MilkCollection> query = _context.MilkCollections.AsNoTracking();

        if (request.FromDate.HasValue)
        {
            query = query.Where(m => m.CollectionDate >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(m => m.CollectionDate <= request.ToDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Shift))
        {
            query = query.Where(m => m.Shift == request.Shift);
        }

        if (request.CollectorId.HasValue)
        {
            query = query.Where(m => m.CollectorId == request.CollectorId.Value);
        }

        if (request.FarmerId.HasValue)
        {
            query = query.Where(m => m.FarmerId == request.FarmerId.Value);
        }

        // Step 4: Calculate totals for ALL matching records.

        long totalRecords = await query.LongCountAsync(cancellationToken);
        decimal totalLiters = await query.Select(m => (decimal?)m.Liters).SumAsync(cancellationToken) ?? 0m;

        // Step 5: Calculate Collector-wise summaries.

        var collectorSummaries = await query
            .GroupBy(m => new
            {
                m.CollectorId,
                m.Collector.CollectorCode,
                CollectorName = m.Collector.Person.FullName
            })
            .Select(g => new AdminCollectorMilkCollectionSummaryResponse
            {
                CollectorId = g.Key.CollectorId,
                CollectorCode = g.Key.CollectorCode,
                CollectorName = g.Key.CollectorName,
                TotalEntries = g.LongCount(),
                TotalLiters = g.Sum(m => m.Liters)
            })
            .OrderBy(x => x.CollectorName)
            .ToListAsync(cancellationToken);

        // Step 6: Calculate pagination.

        long skipCount = ((long)request.PageNumber - 1) * pageSize;

        List<MilkCollectionHistoryResponse> items;

        if (skipCount >= totalRecords)
        {
            items = new List<MilkCollectionHistoryResponse>();
        }
        else
        {
            items = await query
                .OrderByDescending(m => m.CollectionDate)
                .ThenByDescending(m => m.CollectedAtUtc)
                .ThenByDescending(m => m.MilkCollectionId)
                .Skip((int)skipCount)
                .Take(pageSize)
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

        // Step 7: Return complete report.

        int totalPages = (int)((totalRecords + pageSize - 1) / pageSize);

        return new AdminMilkCollectionReportResponse
        {
            PageNumber = request.PageNumber,
            PageSize = pageSize,

            TotalRecords = totalRecords,
            TotalPages = totalPages,
            TotalLiters = totalLiters,

            Items = items,
            CollectorSummaries = collectorSummaries
        };
    }

}
