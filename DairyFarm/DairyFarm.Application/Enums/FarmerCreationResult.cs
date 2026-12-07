
namespace DairyFarm.Application.Enums;

public enum FarmerCreationResult
{
    FarmerAndAssignmentCreated,
    ExistingFarmerAssigned,
    PersonNotFound,
    CollectorAccountNotFound,
    CollectorAccountInactive,
    CollectorRoleRequired,
    CollectorProfileNotFound,
    CollectorProfileInactive,
    ShiftAlreadyAssigned,
    FarmerInactive
}
