
using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/admin/milk-collections")]
[Authorize(Policy = "AdminOnly")]
public class AdminMilkCollectionsController : ControllerBase
{
    private readonly IMilkCollectionService _milkCollectionService;

    public AdminMilkCollectionsController(IMilkCollectionService milkCollectionService)
    {
        _milkCollectionService = milkCollectionService;
    }

    [HttpGet("farmers/{farmerId:int}/history")]
    public async Task<IActionResult> GetFarmerMilkHistory(int farmerId, CancellationToken cancellationToken)
    {
        // Step 1: Validate FarmerId.
        if (farmerId <= 0)
        {
            return BadRequest(new
            {
                message = "Valid FarmerId is required."
            });
        }

        // Step 2: Retrieve the Farmer's complete milk history.
        var history = await _milkCollectionService.GetFarmerHistoryForAdminAsync(farmerId, cancellationToken);

        // Step 3: Return milk history.
        return Ok(history);
    }

    [HttpPut("{milkCollectionId:int}")]
    public async Task<IActionResult> Update(int milkCollectionId, [FromBody] UpdateMilkCollectionRequest request, CancellationToken cancellationToken)
    {
        // Step 1: Get logged-in Admin AppUserId from JWT.
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(
            userIdClaim,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out int adminAppUserId) ||
            adminAppUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Update the milk entry.
        // Admin bypasses the Collector editing deadline.
        var result = await _milkCollectionService.UpdateAsync(
            milkCollectionId,
            request,
            adminAppUserId,
            isAdmin: true,
            cancellationToken);

        // Step 3: Return appropriate response.
        return result switch
        {
            MilkCollectionUpdateResult.Updated =>
                Ok(new
                {
                    message = "Milk entry updated successfully by Admin."
                }),

            MilkCollectionUpdateResult.EntryNotFound =>
                NotFound(new
                {
                    message = "Milk collection entry not found."
                }),

            MilkCollectionUpdateResult.UserAccountNotFound =>
                Unauthorized(new
                {
                    message = "Admin account not found."
                }),

            MilkCollectionUpdateResult.UserAccountInactive =>
                Forbid(),

            MilkCollectionUpdateResult.UserRoleNotAllowed =>
                Forbid(),

            MilkCollectionUpdateResult.InvalidRequest =>
                BadRequest(new
                {
                    message = "Invalid milk collection details."
                }),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }


    [HttpGet("report")]
    public async Task<IActionResult> GetReport([FromQuery] AdminMilkCollectionReportRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var report = await _milkCollectionService.GetAdminReportAsync(request, cancellationToken);
            return Ok(report);

        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }


}
