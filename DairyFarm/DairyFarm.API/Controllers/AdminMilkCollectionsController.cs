
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}
