
namespace DairyFarm.Application.Enums;

public enum MilkCollectionUpdateResult
{
    Updated,

    EntryNotFound,

    UserAccountNotFound,

    UserAccountInactive,

    NotEntryCreator,

    EditingWindowExpired,

    EditingWindowNotConfigured,

    InvalidRequest,

    UserRoleNotAllowed
}
