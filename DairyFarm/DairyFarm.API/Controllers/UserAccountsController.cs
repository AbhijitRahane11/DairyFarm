
using System.Globalization;
using System.Security.Claims;
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Policy = "AdminOnly")]
public class UserAccountsController : ControllerBase
{
    private readonly IUserAccountService _userAccountService;

    public UserAccountsController(
        IUserAccountService userAccountService)
    {
        _userAccountService = userAccountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUserAccount(
        [FromBody] CreateUserAccountRequest request,
        CancellationToken cancellationToken)
    {
        // Step 1: Get the logged-in Admin ID from JWT.
        string? userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(
            userIdClaim,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out int assignedByAppUserId) ||
            assignedByAppUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Create the user account.
        var result = await _userAccountService.CreateUserAccountAsync(
            assignedByAppUserId,
            request,
            cancellationToken);

        // Step 3: Return the appropriate response.
        return result switch
        {
            UserAccountCreationResult.Created =>
                StatusCode(StatusCodes.Status201Created, new
                {
                    message = "User account created successfully. User must change the initial password."
                }),

            UserAccountCreationResult.PersonNotFound =>
                NotFound(new
                {
                    message = "Person not found."
                }),

            UserAccountCreationResult.PersonAlreadyHasAccount =>
                Conflict(new
                {
                    message = "This person already has a login account."
                }),

            UserAccountCreationResult.RoleNotFound =>
                BadRequest(new
                {
                    message = "Requested role does not exist."
                }),

            UserAccountCreationResult.AssigningUserNotFound =>
                Unauthorized(new
                {
                    message = "Creating Admin account was not found or is inactive."
                }),

            UserAccountCreationResult.AssigningUserNotAdmin =>
                Forbid(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
