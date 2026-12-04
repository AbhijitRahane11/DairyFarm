namespace DairyFarm.Application.DTOs.Authentication;

public class LoginUserRecord
{
    public int AppUserId { get; set; }

    public int PersonId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool MustChangePassword { get; set; }

    public int FailedLoginCount { get; set; }

    public DateTime? LockedUntilUtc { get; set; }

    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
    public Guid SecurityStamp { get; set; }
}