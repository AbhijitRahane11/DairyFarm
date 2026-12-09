
namespace DairyFarm.Infrastructure.Entities;

public partial class ApplicationSetting
{
    public int SettingId { get; set; }

    public string SettingKey { get; set; } = string.Empty;

    public string SettingValue { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsEditable { get; set; }

    public bool IsActive { get; set; }

    public int? UpdatedByAppUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    // SQL Server automatically generates this value.
    public byte[] RowVersion { get; set; } = [];

    // Navigation property
    public virtual ICollection<ApplicationSettingHistory>
        SettingHistory
    { get; set; } = [];
}
