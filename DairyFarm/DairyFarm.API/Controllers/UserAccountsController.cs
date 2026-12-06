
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

    public UserAccountsController(IUserAccountService userAccountService)
    {
        _userAccountService = userAccountService;
    }

    [HttpPost]
    public async Task<ActionResult> CreateUserAccount([FromBody] CreateUserAccountRequest request, CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int assignedByAppUserId) || assignedByAppUserId <= 0)
        {
            return Unauthorized(new { messsage = "Invalid Authentication token" });
        }

        var result = await _userAccountService.CreateUserAccountAsync(assignedByAppUserId, request, cancellationToken);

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
                message = "Person Not found."
            }),
            UserAccountCreationResult.PersonAlreadyHasAccount =>
            Conflict(new
            {
                message = "This person already has a login account."
            }),

            UserAccountCreationResult.RoleNotFound =>
            BadRequest(new
            {
                message = "Requested Role not found."
            }),
            UserAccountCreationResult.AssigningUserNotFound =>
            Unauthorized(new
            {
                message = "Creating Admin account was not found or is inactive"
            }),
            UserAccountCreationResult.AssigningUserNotAdmin =>
            Forbid(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };



    }

}