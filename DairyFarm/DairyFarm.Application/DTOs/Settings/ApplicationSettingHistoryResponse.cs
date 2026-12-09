
namespace DairyFarm.Application.DTOs.Settings;

public class ApplicationSettingHistoryResponse
{
    public long SettingHistoryId { get; set; }

    public int SettingId { get; set; }

    public string SettingKey { get; set; } = string.Empty;

    public string OldValue { get; set; } = string.Empty;

    public string NewValue { get; set; } = string.Empty;

    public int ChangedByAppUserId { get; set; }

    public string ChangedByName { get; set; } = string.Empty;

    public string? ChangeReason { get; set; }

    public DateTime ChangedAtUtc { get; set; }
}
