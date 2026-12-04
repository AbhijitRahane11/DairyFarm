
namespace DairyFarm.Application.DTOs.Authentication;

public class PasswordChangeUserRecord
{
    public int AppUserId { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool MustChangePassword { get; set; }
}
