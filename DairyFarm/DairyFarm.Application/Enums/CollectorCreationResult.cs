
namespace DairyFarm.Application.Enums;

public enum CollectorCreationResult
{
    Created,
    PersonNotFound,
    UserAccountNotFound,
    UserAccountInactive,
    UserDoesNotHaveCollectorRole,
    CollectorAlreadyExists
}
