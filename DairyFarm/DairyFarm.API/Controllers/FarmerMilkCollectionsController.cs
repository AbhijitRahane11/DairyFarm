
using System.Globalization;
using System.Security.Claims;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/farmer/milk-collections")]
[Authorize(Policy = "FarmerOnly")]
public class FarmerMilkCollectionsController : ControllerBase
{
    private readonly IMilkCollectionService _milkCollectionService;

    public FarmerMilkCollectionsController(IMilkCollectionService milkCollectionService)
    {
        _milkCollectionService = milkCollectionService;
    }

    [HttpGet("my-history")]
    public async Task<IActionResult> GetMyMilkHistory(CancellationToken cancellationToken)
    {
        // Step 1: Get logged-in Farmer's AppUserId from JWT.
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int farmerAppUserId) || farmerAppUserId <= 0)
        {
            return Unauthorized(new
            {
                message = "Invalid authentication token."
            });
        }

        // Step 2: Retrieve the Farmer's complete milk history.
        var history = await _milkCollectionService.GetMyMilkHistoryAsync(farmerAppUserId, cancellationToken);

        // Step 3: Return history.
        return Ok(history);
    }
}
