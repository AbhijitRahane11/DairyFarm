
namespace DairyFarm.Application.Enums;

public enum MilkCollectionCreationResult
{
    Created,
    FarmerNotFound,
    FarmerInactive,
    CollectorAccountNotFound,
    CollectorAccountInactive,
    CollectorProfileNotFound,
    CollectorProfileInactive,
    FarmerNotAssignedForSelectedShift,
    DuplicateEntry,
    InvalidRequest
}
