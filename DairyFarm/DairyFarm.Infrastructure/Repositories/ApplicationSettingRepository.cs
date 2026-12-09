
using DairyFarm.Application.DTOs.Settings;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Infrastructure.Repositories;

public class ApplicationSettingRepository : IApplicationSettingRepository
{
    private readonly DairyFarmDbContext _context;

    public ApplicationSettingRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    // 1. Retrieve all application settings.
    public async Task<IReadOnlyList<ApplicationSettingResponse>> GetAllAsync(
        string? category = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ApplicationSettings
            .AsNoTracking()
            .AsQueryable();

        // Filter by category when requested.
        if (!string.IsNullOrWhiteSpace(category))
        {
            string normalizedCategory = category.Trim();

            query = query.Where(s =>
                s.Category == normalizedCategory);
        }

        var settings = await query
            .OrderBy(s => s.Category)
            .ThenBy(s => s.DisplayName)
            .ToListAsync(cancellationToken);

        // Convert RowVersion into Base64 for API responses.
        return settings.Select(s => new ApplicationSettingResponse
        {
            SettingId = s.SettingId,
            SettingKey = s.SettingKey,
            SettingValue = s.SettingValue,
            DataType = s.DataType,
            Category = s.Category,
            DisplayName = s.DisplayName,
            Description = s.Description,
            IsEditable = s.IsEditable,
            IsActive = s.IsActive,
            CreatedAtUtc = s.CreatedAtUtc,
            UpdatedAtUtc = s.UpdatedAtUtc,
            RowVersion = Convert.ToBase64String(s.RowVersion)
        }).ToList();
    }

    // 2. Update a setting and save its history.
    public async Task<ApplicationSettingUpdateResult> UpdateAsync(
        int settingId,
        string settingValue,
        int changedByAppUserId,
        string? changeReason,
        byte[] expectedRowVersion,
        CancellationToken cancellationToken = default)
    {
        // Begin database transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        // Find the setting.
        var setting = await _context.ApplicationSettings
            .SingleOrDefaultAsync(
                s => s.SettingId == settingId,
                cancellationToken);

        if (setting == null)
        {
            return ApplicationSettingUpdateResult.SettingNotFound;
        }

        if (!setting.IsEditable)
        {
            return ApplicationSettingUpdateResult.SettingNotEditable;
        }

        if (!setting.IsActive)
        {
            return ApplicationSettingUpdateResult.SettingInactive;
        }

        // Check RowVersion before updating.
        if (!setting.RowVersion.SequenceEqual(expectedRowVersion))
        {
            return ApplicationSettingUpdateResult.ConcurrencyConflict;
        }

        // Preserve the previous value.
        string oldValue = setting.SettingValue;

        // Do not create history for an unchanged value.
        if (oldValue == settingValue)
        {
            await transaction.CommitAsync(cancellationToken);

            return ApplicationSettingUpdateResult.Updated;
        }

        // Get current UTC time.
        DateTime now = DateTime.UtcNow;

        // Update current setting.
        setting.SettingValue = settingValue;
        setting.UpdatedByAppUserId = changedByAppUserId;
        setting.UpdatedAtUtc = now;

        // Create history record.
        var history = new ApplicationSettingHistory
        {
            SettingId = setting.SettingId,
            SettingKey = setting.SettingKey,
            OldValue = oldValue,
            NewValue = settingValue,
            ChangedByAppUserId = changedByAppUserId,
            ChangeReason = changeReason,
            ChangedAtUtc = now
        };

        _context.ApplicationSettingHistory.Add(history);

        try
        {
            // Save setting and history together.
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return ApplicationSettingUpdateResult.Updated;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);

            return ApplicationSettingUpdateResult.ConcurrencyConflict;
        }
    }

    // 3. Retrieve setting change history.
    public async Task<IReadOnlyList<ApplicationSettingHistoryResponse>>
        GetHistoryAsync(
            int settingId,
            CancellationToken cancellationToken = default)
    {
        var history = await (
            from h in _context.ApplicationSettingHistory.AsNoTracking()

            join u in _context.AppUsers
                on h.ChangedByAppUserId equals u.AppUserId

            join p in _context.People
                on u.PersonId equals p.PersonId

            where h.SettingId == settingId

            orderby h.ChangedAtUtc descending

            select new ApplicationSettingHistoryResponse
            {
                SettingHistoryId = h.SettingHistoryId,
                SettingId = h.SettingId,
                SettingKey = h.SettingKey,
                OldValue = h.OldValue,
                NewValue = h.NewValue,
                ChangedByAppUserId = h.ChangedByAppUserId,
                ChangedByName = p.FullName,
                ChangeReason = h.ChangeReason,
                ChangedAtUtc = h.ChangedAtUtc
            })
            .ToListAsync(cancellationToken);

        return history;
    }
}
