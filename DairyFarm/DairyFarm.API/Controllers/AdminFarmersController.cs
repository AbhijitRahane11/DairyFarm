using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers
{
    [ApiController]
    [Route("api/admin/farmers")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminFarmersController : ControllerBase
    {

        private readonly IFarmerService _farmerService;
        public AdminFarmersController(IFarmerService farmerService)
        {
            _farmerService = farmerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFarmers(CancellationToken cancellationToken)
        {
            var farmers = await _farmerService.GetAllForAdminAsync(cancellationToken);
            return Ok(farmers);
        }


    }
}
