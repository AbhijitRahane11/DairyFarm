
using System.Globalization;
using System.Security.Claims;
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/password")]
[Authorize]
public class PasswordController : ControllerBase
{
    private readonly IPasswordChangeService _passwordChangeService;

    public PasswordController(
        IPasswordChangeService passwordChangeService)
    {
        _passwordChangeService = passwordChangeService;
    }

    [HttpPost("change")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        // Step 1: Get AppUserId from the authenticated JWT.
        string? userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(
            userIdClaim,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out int appUserId) || appUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Call the Application service.
        var result = await _passwordChangeService.ChangePasswordAsync(
            appUserId,
            request,
            cancellationToken);

        // Step 3: Return appropriate HTTP response.
        return result switch
        {
            PasswordChangeResult.Changed =>
                Ok(new
                {
                    message = "Password changed successfully. Please log in again."
                }),

            PasswordChangeResult.UserNotFound =>
                NotFound(new
                {
                    message = "User account not found."
                }),

            PasswordChangeResult.AccountInactive =>
                StatusCode(StatusCodes.Status403Forbidden, new
                {
                    message = "Your account is inactive."
                }),

            PasswordChangeResult.CurrentPasswordIncorrect =>
                BadRequest(new
                {
                    message = "Current password is incorrect."
                }),

            PasswordChangeResult.NewPasswordMustBeDifferent =>
                BadRequest(new
                {
                    message = "New password must be different from the current password."
                }),

            PasswordChangeResult.UpdateFailed =>
                StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Unable to update password."
                }),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
