namespace DairyFarm.Application.DTOs.Authentication;

public class AccessTokenResult
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAtUtc { get; set; }
}