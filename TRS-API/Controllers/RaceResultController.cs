using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// A race edition's results. Reading needs only the API key. Approved members of the edition's organization (or admins)
// upload them per distance, as the whole list for the distance at once.
[ApiController]
[Route("event/race-editions/{raceEditionId:int}/results")]
[Produces("application/json")]
[Tags("Results")]
public class RaceResultController(
    IRaceResultRepository results,
    IEventRepository events,
    IOrganizationRepository organizations,
    IUserRepository users) : ControllerBase
{
    private const int MaxResults = 20000;

    /// <summary>Lists a race edition's results.</summary>
    /// <remarks>All distances, sorted by the distances' order, then by overall ranking. Birthdates aren't published; each result has the birth year.</remarks>
    /// <param name="raceEditionId">The race edition's id.</param>
    /// <response code="200">The results.</response>
    /// <response code="404">No race edition has that id.</response>
    [HttpGet]
    [ProducesResponseType<List<RaceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(int raceEditionId, CancellationToken cancellationToken)
    {
        var edition = await events.FindAsync(raceEditionId, cancellationToken);
        if (edition is null || edition.EventType != EventType.RaceEdition)
        {
            return NotFound();
        }

        return Ok(await results.ListAsync(raceEditionId, null, cancellationToken));
    }

    /// <summary>Lists the results on one of a race edition's distances.</summary>
    /// <remarks>Sorted by overall ranking. Birthdates aren't published; each result has the birth year.</remarks>
    /// <param name="raceEditionId">The race edition's id.</param>
    /// <param name="raceDistanceId">The distance's id, from the edition's distances.</param>
    /// <response code="200">The results.</response>
    /// <response code="404">No race edition has that id, or the distance isn't one of its distances.</response>
    [HttpGet("~/event/race-editions/{raceEditionId:int}/distances/{raceDistanceId:int}/results")]
    [ProducesResponseType<List<RaceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListForDistance(int raceEditionId, int raceDistanceId, CancellationToken cancellationToken)
    {
        if (!(await events.FindDistanceIdsAsync(raceEditionId, cancellationToken)).Contains(raceDistanceId))
        {
            return NotFound();
        }

        return Ok(await results.ListAsync(raceEditionId, raceDistanceId, cancellationToken));
    }

    /// <summary>Uploads the results on one of a race edition's distances, replacing its current results.</summary>
    /// <remarks>
    /// The body is the whole list of results for the distance, at most 20 000, e.g. imported from the timing company's
    /// file. The results are meant to be checked by the frontend first, but are validated again; if any is invalid,
    /// nothing is saved and the current results stay. An empty list removes the distance's results.
    /// The logged in user must be an approved member of the edition's organization, or an admin.
    /// </remarks>
    /// <param name="raceEditionId">The race edition's id.</param>
    /// <param name="raceDistanceId">The distance's id, from the edition's distances.</param>
    /// <response code="200">The results were saved; the response is the distance's results.</response>
    /// <response code="400">A result is invalid, or there are too many results.</response>
    /// <response code="403">The logged in user may not edit the edition.</response>
    /// <response code="404">No race edition has that id, or the distance isn't one of its distances.</response>
    [HttpPut("~/event/race-editions/{raceEditionId:int}/distances/{raceDistanceId:int}/results")]
    [Authorize]
    [Consumes("application/json")]
    [ProducesResponseType<List<RaceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Upload(int raceEditionId, int raceDistanceId, List<RaceResultInputDto> dto, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var edition = await events.FindAsync(raceEditionId, cancellationToken);
        if (edition is null || edition.EventType != EventType.RaceEdition
            || !(await events.FindDistanceIdsAsync(raceEditionId, cancellationToken)).Contains(raceDistanceId))
        {
            return NotFound();
        }

        var member = await organizations.FindMemberAsync(edition.OrganizationId, userId, cancellationToken);
        if (member is not { Status: MembershipStatus.Approved } && await users.FindAsync(userId, cancellationToken) is not { Admin: true })
        {
            return Forbid();
        }

        if (dto.Count > MaxResults)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxResults} results can be uploaded at once.");
        }
        if (dto.Any(r => r is null))
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The list may not contain null.");
        }

        await results.ReplaceAsync(raceEditionId, raceDistanceId, dto, cancellationToken);
        return Ok(await results.ListAsync(raceEditionId, raceDistanceId, cancellationToken));
    }
}
