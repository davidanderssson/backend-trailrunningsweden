using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRS_API.Authorization;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// Races that are held again and again; each time is a race edition (an event). Reading needs only the API key.
// Creating, changing and deleting needs a logged in admin.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Races")]
public class RaceController(IRaceRepository races, IChallengeRepository challenges) : ControllerBase
{
    /// <summary>Lists races.</summary>
    /// <remarks>A race's editions are listed by GET /event?raceId=.</remarks>
    /// <response code="200">The races, sorted by name.</response>
    [HttpGet]
    [ProducesResponseType<List<RaceDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await races.ListAsync(cancellationToken));
    }

    /// <summary>Gets a race.</summary>
    /// <param name="id">The race's id.</param>
    /// <response code="200">The race.</response>
    /// <response code="404">The race does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<RaceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var race = await races.FindAsync(id, cancellationToken);
        return race is null ? NotFound() : Ok(race);
    }

    /// <summary>Creates a race.</summary>
    /// <response code="201">The race was created.</response>
    /// <response code="400">The request body is invalid.</response>
    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<RaceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(RaceInputDto dto, CancellationToken cancellationToken)
    {
        var race = await races.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = race.Id }, race);
    }

    /// <summary>Updates a race.</summary>
    /// <param name="id">The race's id.</param>
    /// <response code="200">The updated race.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">The race does not exist.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<RaceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, RaceInputDto dto, CancellationToken cancellationToken)
    {
        var race = await races.UpdateAsync(id, dto, cancellationToken);
        return race is null ? NotFound() : Ok(race);
    }

    /// <summary>Deletes a race.</summary>
    /// <remarks>A race with editions cannot be deleted until its editions are deleted.</remarks>
    /// <param name="id">The race's id.</param>
    /// <response code="204">The race was deleted.</response>
    /// <response code="404">The race does not exist.</response>
    /// <response code="409">The race has editions, or is part of a challenge.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await races.HasEditionsAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "The race has editions.");
        }
        if (await challenges.UsesRaceAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "The race is part of a challenge.");
        }

        return await races.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
