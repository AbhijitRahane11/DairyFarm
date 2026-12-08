
using System.Globalization;
using System.Security.Claims;
using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/farmers")]
[Authorize(Policy = "CollectorOnly")]
public class FarmersController : ControllerBase
{
    private readonly IFarmerService _farmerService;

    public FarmersController(IFarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrAssign([FromBody] CreateFarmerRequest request, CancellationToken cancellationToken)
    {
        // Step 1: Get logged-in Collector's AppUserId.
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(
            userIdClaim,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out int collectorAppUserId) ||
            collectorAppUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Create Farmer or assign existing Farmer.
        var result = await _farmerService.CreateOrAssignAsync(collectorAppUserId, request, cancellationToken);

        // Step 3: Return appropriate response.
        return result switch
        {
            FarmerCreationResult.FarmerAndAssignmentCreated =>
                StatusCode(StatusCodes.Status201Created, new
                {
                    message = "Farmer created and assigned to your selected shift."
                }),

            FarmerCreationResult.ExistingFarmerAssigned =>
                Ok(new
                {
                    message = "Existing Farmer successfully added to your selected shift."
                }),

            FarmerCreationResult.PersonNotFound =>
                NotFound(new
                {
                    message = "Person not found."
                }),

            FarmerCreationResult.ShiftAlreadyAssigned =>
                Conflict(new
                {
                    message = "This Farmer already has an active Collector for this shift."
                }),

            FarmerCreationResult.FarmerInactive =>
                Conflict(new
                {
                    message = "This Farmer account is inactive."
                }),

            FarmerCreationResult.CollectorAccountNotFound =>
                Unauthorized(new
                {
                    message = "Collector account not found."
                }),

            FarmerCreationResult.CollectorAccountInactive =>
                Forbid(),

            FarmerCreationResult.CollectorRoleRequired =>
                Forbid(),

            FarmerCreationResult.CollectorProfileNotFound =>
                Conflict(new
                {
                    message = "Collector business profile not found."
                }),

            FarmerCreationResult.CollectorProfileInactive =>
                Forbid(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }



    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return BadRequest(new
            {
                message = "Search term is required"
            });
        }

        var farmers = await _farmerService.SearchAsync(term, cancellationToken);
        return Ok(farmers);
    }



    [HttpGet("assigned")]
    public async Task<IActionResult> GetAssignedFarmers([FromQuery] string shift, CancellationToken cancellationToken)
    {
        // Step 1: Validate shift.
        if (string.IsNullOrWhiteSpace(shift) || (!shift.Equals("Morning", StringComparison.OrdinalIgnoreCase) && !shift.Equals("Evening", StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new { message = "Shift must be Morning or Evening." });
        }

        // Step 2: Get logged-in Collector ID from JWT.
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int collectorAppUserId) || collectorAppUserId <= 0)
        {
            return Unauthorized(new { message = "Invalid authentication token." });
        }

        // Step 3: Retrieve assigned Farmers.
        var farmers = await _farmerService.GetAssignedFarmersAsync(collectorAppUserId, shift, cancellationToken);
        // Step 4: Return results.
        return Ok(farmers);
    }


}
