
namespace DairyFarm.Application.Enums;

public enum UserAccountCreationResult
{
    Created,
    PersonNotFound,
    PersonAlreadyHasAccount,
    RoleNotFound,
    AssigningUserNotFound,
    AssigningUserNotAdmin
}
