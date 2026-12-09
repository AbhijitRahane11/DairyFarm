
using System.Globalization;
using System.Security.Claims;
using DairyFarm.Application.DTOs.Settings;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/admin/settings")]
[Authorize(Policy = "AdminOnly")]
public class AdminSettingsController : ControllerBase
{
    private readonly IApplicationSettingService _settingService;

    public AdminSettingsController(IApplicationSettingService settingService)
    {
        _settingService = settingService;
    }

    // GET: api/admin/settings
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, CancellationToken cancellationToken)
    {
        var settings = await _settingService.GetAllAsync(category, cancellationToken);

        return Ok(settings);
    }

    // PUT: api/admin/settings/1
    [HttpPut("{settingId:int}")]
    public async Task<IActionResult> Update(int settingId, [FromBody] UpdateApplicationSettingRequest request, CancellationToken cancellationToken)
    {
        // Step 1: Get logged-in Admin AppUserId from JWT.
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int adminAppUserId) || adminAppUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Update the setting.
        var result = await _settingService.UpdateAsync(settingId, request, adminAppUserId, cancellationToken);

        // Step 3: Return the appropriate response.
        return result switch
        {
            ApplicationSettingUpdateResult.Updated =>
                Ok(new
                {
                    message = "Application setting updated successfully."
                }),

            ApplicationSettingUpdateResult.SettingNotFound =>
                NotFound(new
                {
                    message = "Application setting not found."
                }),

            ApplicationSettingUpdateResult.SettingNotEditable =>
                Conflict(new
                {
                    message = "This setting cannot be edited."
                }),

            ApplicationSettingUpdateResult.SettingInactive =>
                Conflict(new
                {
                    message = "This setting is inactive."
                }),

            ApplicationSettingUpdateResult.ConcurrencyConflict =>
                Conflict(new
                {
                    message = "This setting was modified by another Admin. Refresh and try again."
                }),

            ApplicationSettingUpdateResult.InvalidRequest =>
                BadRequest(new
                {
                    message = "Invalid setting update request."
                }),

            ApplicationSettingUpdateResult.InvalidValue =>
                BadRequest(new
                {
                    message = "The value does not match the setting's required data type."
                }),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // GET: api/admin/settings/1/history
    [HttpGet("{settingId:int}/history")]
    public async Task<IActionResult> GetHistory(int settingId, CancellationToken cancellationToken)
    {
        if (settingId <= 0)
        {
            return BadRequest(new
            {
                message = "Valid SettingId is required."
            });
        }

        var history = await _settingService.GetHistoryAsync(settingId, cancellationToken);

        return Ok(history);
    }
}
