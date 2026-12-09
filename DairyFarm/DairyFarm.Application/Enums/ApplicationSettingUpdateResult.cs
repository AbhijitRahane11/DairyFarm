
namespace DairyFarm.Application.Enums;

public enum ApplicationSettingUpdateResult
{
    Updated,
    SettingNotFound,
    SettingNotEditable,
    SettingInactive,
    ConcurrencyConflict, 
    InvalidRequest,
    InvalidValue
}
