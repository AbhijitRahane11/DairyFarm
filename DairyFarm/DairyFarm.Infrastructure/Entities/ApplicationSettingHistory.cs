
namespace DairyFarm.Infrastructure.Entities;

public partial class ApplicationSettingHistory
{
    public long SettingHistoryId { get; set; }

    public int SettingId { get; set; }

    public string SettingKey { get; set; } = string.Empty;

    public string OldValue { get; set; } = string.Empty;

    public string NewValue { get; set; } = string.Empty;

    public int ChangedByAppUserId { get; set; }

    public string? ChangeReason { get; set; }

    public DateTime ChangedAtUtc { get; set; }

    // Navigation properties
    public virtual ApplicationSetting Setting { get; set; } = null!;

    public virtual AppUser ChangedByAppUser { get; set; } = null!;
}
 