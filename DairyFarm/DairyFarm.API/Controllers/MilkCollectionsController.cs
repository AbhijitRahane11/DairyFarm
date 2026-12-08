using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace DairyFarm.API.Controllers
{
    [ApiController]
    [Route("api/milk-collections")]
    [Authorize(Policy = "CollectorOnly")]
    public class MilkCollectionsController : ControllerBase
    {
        private readonly IMilkCollectionService _milkCollectionService;
        public MilkCollectionsController(IMilkCollectionService milkCollectionService)
        {
            _milkCollectionService = milkCollectionService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMilkCollectionRequest request, CancellationToken cancellationToken)
        {
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int collectorAppUserId) || collectorAppUserId <= 0)
            {
                return Unauthorized(new { message = "Invalid authentication token." });
            }

            var result = await _milkCollectionService.CreateAsync(collectorAppUserId, request, cancellationToken);

            return result switch
            {
                MilkCollectionCreationResult.Created =>
                StatusCode(StatusCodes.Status201Created, new
                {
                    message = "Milk collection record created successfully."
                }),
                MilkCollectionCreationResult.FarmerNotFound =>
                NotFound(new { message = "Farmer not found." }),

                MilkCollectionCreationResult.FarmerInactive =>
                Conflict(new { message = "Famer is inactive." }),
                MilkCollectionCreationResult.CollectorAccountNotFound =>
                Unauthorized(new { message = "Collector account not found." }),

                MilkCollectionCreationResult.CollectorAccountInactive =>
                Forbid(),
                MilkCollectionCreationResult.CollectorProfileNotFound =>
                Conflict(new { message = "Collector profile not found." }),

                MilkCollectionCreationResult.CollectorProfileInactive =>
                Forbid(),

                MilkCollectionCreationResult.DuplicateEntry =>
                Conflict(new { message = "Milk entry already exists for this farmer, date and shift." }),

                MilkCollectionCreationResult.InvalidRequest =>
                BadRequest(new { message = "Invalid milk collection details." }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };

        }
    }
}