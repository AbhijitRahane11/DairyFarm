namespace DairyFarm.Application.Configuration;

public class AuthenticationSettings
{
    public int MaxFailedLoginAttempts { get; set; } = 5;

    public int LockoutDurationMinutes { get; set; } = 15;
}