
namespace DairyFarm.Application.Enums;

public enum PasswordChangeResult
{
    Changed,
    UserNotFound,
    AccountInactive,
    CurrentPasswordIncorrect,
    NewPasswordMustBeDifferent,
    UpdateFailed
}
