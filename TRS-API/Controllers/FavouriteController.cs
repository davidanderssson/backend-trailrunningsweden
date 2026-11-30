using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// The logged in user's favourite events. The user is always the one in the access token.
[ApiController]
[Route("[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Favourites")]
public class FavouriteController(IFavouriteEventRepository favourites, IEventRepository events) : ControllerBase
{
    /// <summary>Lists the logged in user's favourite events.</summary>
    /// <response code="200">The favourite events, sorted by start time.</response>
    [HttpGet]
    [ProducesResponseType<List<EventDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        return Ok(await events.ListFavouritesAsync(userId, cancellationToken));
    }

    /// <summary>Adds an event to the logged in user's favourites.</summary>
    /// <remarks>Adding an event that already is a favourite changes nothing.</remarks>
    /// <param name="eventId">The event's id.</param>
    /// <response code="204">The event is a favourite.</response>
    /// <response code="404">The event does not exist.</response>
    [HttpPut("{eventId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(int eventId, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        if (await events.FindOrganizationIdAsync(eventId, cancellationToken) is null)
        {
            return NotFound();
        }

        await favourites.AddAsync(userId, eventId, cancellationToken);
        return NoContent();
    }

    /// <summary>Removes an event from the logged in user's favourites.</summary>
    /// <param name="eventId">The event's id.</param>
    /// <response code="204">The event was removed from the favourites.</response>
    /// <response code="404">The event is not one of the user's favourites.</response>
    [HttpDelete("{eventId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int eventId, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        return await favourites.RemoveAsync(userId, eventId, cancellationToken) ? NoContent() : NotFound();
    }
}
