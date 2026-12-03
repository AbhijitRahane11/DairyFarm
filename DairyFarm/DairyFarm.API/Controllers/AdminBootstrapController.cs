
using System.Security.Cryptography;
using System.Text;
using DairyFarm.Application.Configuration;
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/admin-bootstrap")]
[AllowAnonymous]
public class AdminBootstrapController : ControllerBase
{
    private readonly IAdminBootstrapService _adminBootstrapService;
    private readonly BootstrapAdminSettings _settings;

    public AdminBootstrapController(
        IAdminBootstrapService adminBootstrapService,
        IOptions<BootstrapAdminSettings> options)
    {
        _adminBootstrapService = adminBootstrapService;
        _settings = options.Value;
    }

    [HttpPost]
    public async Task<IActionResult> CreateInitialAdmin(
        [FromBody] BootstrapAdminRequest request,
        [FromHeader(Name = "X-Admin-Bootstrap-Secret")]
        string? bootstrapSecret,
        CancellationToken cancellationToken)
    {
        // Step 1: Verify bootstrap secret.
        if (!IsValidBootstrapSecret(bootstrapSecret))
        {
            return Unauthorized(new
            {
                message = "Invalid bootstrap secret."
            });
        }

        // Step 2: Create initial Admin account.
        var result = await _adminBootstrapService.CreateInitialAdminAsync(
            request,
            cancellationToken);

        // Step 3: Return appropriate HTTP response.
        return result switch
        {
            BootstrapAdminCreationResult.Created =>
                StatusCode(StatusCodes.Status201Created, new
                {
                    message = "Initial Admin account created successfully. Please log in and change your initial password."
                }),

            BootstrapAdminCreationResult.PersonNotFound =>
                NotFound(new
                {
                    message = "Person not found."
                }),

            BootstrapAdminCreationResult.PersonAlreadyHasAccount =>
                Conflict(new
                {
                    message = "This person already has a login account."
                }),

            BootstrapAdminCreationResult.BootstrapAlreadyCompleted =>
                Conflict(new
                {
                    message = "Initial Admin setup has already been completed."
                }),

            BootstrapAdminCreationResult.AdminRoleNotFound =>
                StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Admin role is not configured in the database."
                }),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    private bool IsValidBootstrapSecret(string? providedSecret)
    {
        if (string.IsNullOrWhiteSpace(providedSecret))
        {
            return false;
        }

        byte[] expectedBytes = Encoding.UTF8.GetBytes(_settings.Secret);
        byte[] providedBytes = Encoding.UTF8.GetBytes(providedSecret);

        return expectedBytes.Length == providedBytes.Length && CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}
