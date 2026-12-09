
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.Settings;

public class UpdateApplicationSettingRequest
{
    [Required]
    public string SettingValue { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ChangeReason { get; set; }

    // Original database RowVersion, encoded as Base64
    [Required]
    public string RowVersion { get; set; } = string.Empty;
}
