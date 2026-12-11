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




        [HttpPut("{milkCollectionId:int}")]
        public async Task<IActionResult> Update(int milkCollectionId, [FromBody] UpdateMilkCollectionRequest request, CancellationToken cancellationToken)
        {
            // Step 1: Get logged-in Collector AppUserId from JWT.
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int collectorAppUserId) || collectorAppUserId <= 0)
            {
                return Unauthorized(new
                {
                    message = "Invalid authentication token."
                });
            }

            // Step 2: Update the milk entry.
            // This endpoint is Collector-only.
            var result = await _milkCollectionService.UpdateAsync(milkCollectionId, request, collectorAppUserId, isAdmin: false, cancellationToken);

            // Step 3: Return appropriate response.
            return result switch
            {
                MilkCollectionUpdateResult.Updated =>
                    Ok(new
                    {
                        message = "Milk entry updated successfully."
                    }),

                MilkCollectionUpdateResult.EntryNotFound =>
                    NotFound(new
                    {
                        message = "Milk collection entry not found."
                    }),

                MilkCollectionUpdateResult.UserAccountNotFound =>
                    Unauthorized(new
                    {
                        message = "User account not found."
                    }),

                MilkCollectionUpdateResult.UserAccountInactive =>
                    Forbid(),

                MilkCollectionUpdateResult.UserRoleNotAllowed =>
                    Forbid(),

                MilkCollectionUpdateResult.NotEntryCreator =>
                    Forbid(),

                MilkCollectionUpdateResult.EditingWindowExpired =>
                    Conflict(new
                    {
                        message = "Editing time has expired. Contact Admin for corrections."
                    }),

                MilkCollectionUpdateResult.EditingWindowNotConfigured =>
                    Conflict(new
                    {
                        message = "Editing permission is not available for this entry."
                    }),

                MilkCollectionUpdateResult.InvalidRequest =>
                    BadRequest(new
                    {
                        message = "Invalid milk collection details."
                    }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }



        [HttpGet("my-daily")]
        public async Task<IActionResult> GetMyDailyCollections([FromQuery] DateOnly date, [FromQuery] string shift, CancellationToken cancellationToken)
        {
            // Step 1: Validate date.
            if (date == default)
            {
                return BadRequest(new { message = "Valid collection date is required." });
            }

            // Step 2: Validate shift.
            if (string.IsNullOrWhiteSpace(shift) || (!shift.Equals("Morning", StringComparison.OrdinalIgnoreCase) && !shift.Equals("Evening", StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new { message = "Shift must be Morning or Evening." });
            }

            // Step 3: Get logged-in Collector AppUserId.
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int collectorAppUserId) || collectorAppUserId <= 0)
            {
                return Unauthorized(new { message = "Invalid authentication token." });
            }

            // Step 4: Retrieve actual milk collections.
            var collections = await _milkCollectionService.GetMyDailyCollectionsAsync(collectorAppUserId, date, shift, cancellationToken);

            return Ok(collections);
        }



        [HttpGet("farmers/{farmerId:int}/history")]
        public async Task<IActionResult> GetMyFarmerHistory(int farmerId, CancellationToken cancellationToken)
        {
            // Step 1: Validate FarmerId.
            if (farmerId <= 0)
            {
                return BadRequest(new { message = "Valid FarmerId is required." });
            }

            // Step 2: Get logged-in Collector AppUserId.
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, NumberStyles.None, CultureInfo.InvariantCulture, out int collectorAppUserId) || collectorAppUserId <= 0)
            {
                return Unauthorized(new { message = "Invalid authentication token." });
            }

            // Step 3: Retrieve only this Collector's records.
            var history = await _milkCollectionService.GetMyFarmerHistoryAsync(collectorAppUserId, farmerId, cancellationToken);

            return Ok(history);
        }



    }
}