using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DairyFarm.Application.DTOs.People;
using DairyFarm.Application.Exceptions;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
namespace DairyFarm.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "AdminOrCollector")]
public class PeopleController : ControllerBase
{
    private readonly IPersonService _personService;

    public PeopleController(IPersonService personService)
    {
        _personService = personService;
    }


    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PersonResponse>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest("Invalid Pagination Values.");

        var people = await _personService.GetPageAsync(pageNumber, pageSize, cancellationToken);
        return Ok(people);

    }



    [HttpGet("{Id:int}")]
    public async Task<ActionResult<PersonResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var person = await _personService.GetByIdAsync(id, cancellationToken);
        if (person == null)
            return NotFound(new { message = "Person Not found" });
        return Ok(person);
    }


    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<PersonResponse>>> Search([FromQuery] string term, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return BadRequest(new { message = "Search term is required." });
        }
        var people = await _personService.SearchAsync(term, cancellationToken);

        return Ok(people);
    }


    [HttpPost]
    public async Task<ActionResult<PersonResponse>> Create([FromBody] CreatePersonRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var person = await _personService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = person.PersonId }, person);

        }
        catch (DuplicatePersonContactException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

    }


    [HttpPut("{id:int}")]
    public async Task<ActionResult<PersonResponse>> Update(int id, [FromBody] UpdatePersonRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var person = await _personService.UpdateAsync(id, request, cancellationToken);

            if (person == null)
                return NotFound(new { message = "Person Not Found" });

            return Ok(person);
        }
        catch (DuplicatePersonContactException e)
        {
            return Conflict(new { message = e.Message });
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { message = e.Message });
        }
    }


}
