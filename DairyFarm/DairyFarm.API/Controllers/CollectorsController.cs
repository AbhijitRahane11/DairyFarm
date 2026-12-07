using DairyFarm.Application.DTOs.Collectors;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DairyFarm.API.Controllers;

[ApiController]
[Route("api/collectors")]
[Authorize(Policy = "AdminOnly")]
public class CollectorsController : ControllerBase
{
    private readonly ICollectorService _collectorService;

    public CollectorsController(ICollectorService collectorService)
    {
        _collectorService = collectorService;
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateCollectorRequest request, CancellationToken cancellationToken)
    {

        var result = await _collectorService.CreateAsync(request, cancellationToken);

        return result switch
        {
            CollectorCreationResult.Created =>
            StatusCode(StatusCodes.Status201Created, new
            {
                message = "Collector profile created successfully."
            }),

            CollectorCreationResult.PersonNotFound =>
            NotFound(new
            {
                message = "Person Not Found."
            }),

            CollectorCreationResult.UserAccountNotFound =>
            NotFound(new
            {
                message = "User Account not found."
            }),
            CollectorCreationResult.UserAccountInactive =>
            Conflict(new
            {
                message = "This User's Login Account is inactive "
            }),
            CollectorCreationResult.UserDoesNotHaveCollectorRole =>
            Conflict(new
            {
                message = "This user does not have the collector role."
            }),
            CollectorCreationResult.CollectorAlreadyExists =>
            Conflict(new
            {
                message = "Collector Profile already exists."
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}