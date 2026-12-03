
namespace DairyFarm.Application.DTOs.Authentication;

public class LoginResponse
{
    public int AppUserId { get; set; }

    public int PersonId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public IReadOnlyList<string> Roles { get; set; }
        = Array.Empty<string>();

    public bool MustChangePassword { get; set; }

    public AccessTokenResult Token { get; set; } = new();
}
