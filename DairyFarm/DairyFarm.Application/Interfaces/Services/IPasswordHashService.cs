using DairyFarm.Application.Enums;

namespace DairyFarm.Application.Interfaces.Services;

public interface IPasswordHashService
{
    string HashPassword(string password);

    PasswordVerificationStatus VerifyPassword(string storedHash, string providedPassword);
}