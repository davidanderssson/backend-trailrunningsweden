using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// Reading needs only the API key. Approved members of the organization (or admins) can create and update
// its events; only its owners (or admins) can delete them.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Events")]
public class EventController(
    IEventRepository events,
    IOrganizationRepository organizations,
    IUserRepository users,
    ISurfaceRepository surfaces,
    IRaceCategoryRepository raceCategories,
    IRaceRepository races,
    IEquipmentRepository equipment,
    IRaceResultRepository results,
    IChallengeRepository challenges) : ControllerBase
{
    // Year and month filters follow Swedish local time, so an event at 00:30 on 1 June counts as June
    private static readonly TimeZoneInfo SwedishTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    /// <summary>Lists events, sorted by start time.</summary>
    /// <remarks>
    /// All filters are optional and can be combined. Year and month select events that take place, fully or partly,
    /// in that year or month (Swedish time); a month needs a year.
    /// </remarks>
    /// <param name="organizationId">Only events arranged by this organization.</param>
    /// <param name="year">Only events in this year.</param>
    /// <param name="month">Only events in this month (1-12) of the given year.</param>
    /// <param name="countryId">Only events in this country.</param>
    /// <param name="provinceId">Only events in this province, including events in its municipalities that also belong to another province.</param>
    /// <param name="municipalityId">Only events in this municipality.</param>
    /// <param name="eventType">Only events of this type, e.g. "RaceEdition".</param>
    /// <param name="raceId">Only the editions of this race.</param>
    /// <response code="200">The events.</response>
    /// <response code="400">The filters are invalid, e.g. a month without a year.</response>
    [HttpGet]
    [ProducesResponseType<List<EventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List(
        [FromQuery] int? organizationId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] int? countryId,
        [FromQuery] int? provinceId,
        [FromQuery] int? municipalityId,
        [FromQuery] EventType? eventType,
        [FromQuery] int? raceId,
        CancellationToken cancellationToken)
    {
        if (month is not null && year is null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A month filter needs a year.");
        }
        if (year is < 2000 or > 2100)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The year must be between 2000 and 2100.");
        }
        if (month is < 1 or > 12)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The month must be between 1 and 12.");
        }

        DateTimeOffset? from = null, to = null;
        if (year is not null)
        {
            var start = new DateTime(year.Value, month ?? 1, 1);
            var end = month is null ? start.AddYears(1) : start.AddMonths(1);
            from = ToSwedishTime(start);
            to = ToSwedishTime(end);
        }

        var filter = new EventFilter(organizationId, from, to, countryId, provinceId, municipalityId, eventType, raceId);
        return Ok(await events.ListAsync(filter, cancellationToken));
    }

    /// <summary>Gets an event.</summary>
    /// <param name="id">The event's id.</param>
    /// <response code="200">The event.</response>
    /// <response code="404">The event does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EventDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var found = await events.FindAsync(id, cancellationToken);
        return found is null ? NotFound() : Ok(found);
    }

    /// <summary>Gets an event by its slug.</summary>
    /// <param name="slug">The event's slug in any language.</param>
    /// <response code="200">The event.</response>
    /// <response code="404">No event has that slug.</response>
    [HttpGet("slug/{slug}")]
    [ProducesResponseType<EventDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var found = await events.FindBySlugAsync(slug, cancellationToken);
        return found is null ? NotFound() : Ok(found);
    }

    /// <summary>Creates a race edition.</summary>
    /// <remarks>
    /// The edition belongs to a race from GET /race.
    /// The logged in user must be an approved member of the organization, or an admin.
    /// The country and province are filled in from the most specific location given.
    /// Each distance's surface percentages may add up to at most 1 (100%).
    /// </remarks>
    /// <response code="201">The race edition was created.</response>
    /// <response code="400">The request body is invalid; the organization, race, a race category, a surface or a shoe does not exist; a distance id isn't one of the edition's distances; or the location is invalid.</response>
    /// <response code="403">The logged in user is not an approved member of the organization, nor an admin.</response>
    /// <response code="409">Another event already uses one of the slugs, in some language.</response>
    [HttpPost("race-editions")]
    [Authorize]
    [Consumes("application/json")]
    [ProducesResponseType<EventDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateRaceEdition(RaceEditionInputDto dto, CancellationToken cancellationToken)
    {
        if (await InvalidRaceReferencesProblemAsync(dto, [], cancellationToken) is { } problem)
        {
            return problem;
        }

        return await CreateEventAsync(dto, location => events.CreateRaceEditionAsync(dto, location, cancellationToken), cancellationToken);
    }

    /// <summary>Updates a race edition.</summary>
    /// <remarks>
    /// The logged in user must be an approved member of the edition's organization, or an admin. Moving the edition to
    /// another organization also requires being an approved member of that one.
    /// A distance with the id of one of the edition's current distances updates it, keeping its id; one without an id
    /// is added; current distances that aren't listed are deleted, together with their shoe links. A distance with results,
    /// or that is part of a challenge, can't be deleted.
    /// </remarks>
    /// <param name="id">The race edition's id.</param>
    /// <response code="200">The updated race edition.</response>
    /// <response code="400">The request body is invalid; the organization, race, a race category, a surface or a shoe does not exist; a distance id isn't one of the edition's distances; a distance with results or in a challenge would be deleted; or the location is invalid.</response>
    /// <response code="403">The logged in user may not edit the edition, or may not move it to that organization.</response>
    /// <response code="404">No race edition has that id.</response>
    /// <response code="409">Another event already uses one of the slugs, in some language.</response>
    [HttpPut("race-editions/{id:int}")]
    [Authorize]
    [Consumes("application/json")]
    [ProducesResponseType<EventDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateRaceEdition(int id, RaceEditionInputDto dto, CancellationToken cancellationToken)
    {
        var currentDistanceIds = await events.FindDistanceIdsAsync(id, cancellationToken);
        if (await InvalidRaceReferencesProblemAsync(dto, currentDistanceIds, cancellationToken) is { } problem)
        {
            return problem;
        }

        return await UpdateEventAsync(id, EventType.RaceEdition, dto, location => events.UpdateRaceEditionAsync(id, dto, location, cancellationToken), cancellationToken);
    }

    /// <summary>Creates a trip.</summary>
    /// <remarks>
    /// The logged in user must be an approved member of the organization, or an admin.
    /// The country and province are filled in from the most specific location given.
    /// </remarks>
    /// <response code="201">The trip was created.</response>
    /// <response code="400">The request body is invalid, the organization does not exist, or the location is invalid.</response>
    /// <response code="403">The logged in user is not an approved member of the organization, nor an admin.</response>
    /// <response code="409">Another event already uses one of the slugs, in some language.</response>
    [HttpPost("trips")]
    [Authorize]
    [Consumes("application/json")]
    [ProducesResponseType<EventDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateTrip(TripInputDto dto, CancellationToken cancellationToken)
    {
        return CreateEventAsync(dto, location => events.CreateTripAsync(dto, location, cancellationToken), cancellationToken);
    }

    /// <summary>Updates a trip.</summary>
    /// <remarks>
    /// The logged in user must be an approved member of the trip's organization, or an admin. Moving the trip to
    /// another organization also requires being an approved member of that one.
    /// </remarks>
    /// <param name="id">The trip's id.</param>
    /// <response code="200">The updated trip.</response>
    /// <response code="400">The request body is invalid, the organization does not exist, or the location is invalid.</response>
    /// <response code="403">The logged in user may not edit the trip, or may not move it to that organization.</response>
    /// <response code="404">No trip has that id.</response>
    /// <response code="409">Another event already uses one of the slugs, in some language.</response>
    [HttpPut("trips/{id:int}")]
    [Authorize]
    [Consumes("application/json")]
    [ProducesResponseType<EventDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateTrip(int id, TripInputDto dto, CancellationToken cancellationToken)
    {
        return UpdateEventAsync(id, EventType.Trip, dto, location => events.UpdateTripAsync(id, dto, location, cancellationToken), cancellationToken);
    }

    /// <summary>Deletes an event.</summary>
    /// <remarks>The logged in user must be an approved owner of the event's organization, or an admin.</remarks>
    /// <param name="id">The event's id.</param>
    /// <response code="204">The event was deleted.</response>
    /// <response code="403">The logged in user is not an owner of the organization, nor an admin.</response>
    /// <response code="404">The event does not exist.</response>
    /// <response code="409">The race edition, or one of its distances, is part of a challenge.</response>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        if (await events.FindOrganizationIdAsync(id, cancellationToken) is not { } organizationId)
        {
            return NotFound();
        }

        if (!await IsAdminAsync(userId, cancellationToken))
        {
            var member = await organizations.FindMemberAsync(organizationId, userId, cancellationToken);
            if (member is not { Status: MembershipStatus.Approved, MemberType: MemberType.Owner })
            {
                return Forbid();
            }
        }

        if (await challenges.UsesRaceEditionAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "The race edition, or one of its distances, is part of a challenge.");
        }

        return await events.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    // Shared by the create endpoints of all event types: checks the organization, access and location, then creates
    private async Task<IActionResult> CreateEventAsync(
        EventInputDto dto, Func<EventLocation, Task<EventDto>> create, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        if (await organizations.FindAsync(dto.OrganizationId, cancellationToken) is null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Organization {dto.OrganizationId} does not exist.");
        }

        if (!await CanEditAsync(dto.OrganizationId, userId, cancellationToken))
        {
            return Forbid();
        }

        var location = await events.ResolveLocationAsync(dto.CountryId, dto.ProvinceId, dto.MunicipalityId, cancellationToken);
        if (location.Error is not null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: location.Error);
        }

        if (await events.SlugInUseAsync(dto.Slug, null, cancellationToken))
        {
            return SlugInUseProblem();
        }

        try
        {
            var created = await create(location);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugInUseProblem();
        }
    }

    // Shared by the update endpoints of all event types. The event must exist and be of the given type.
    private async Task<IActionResult> UpdateEventAsync(
        int id, EventType eventType, EventInputDto dto, Func<EventLocation, Task<bool>> update, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var existing = await events.FindAsync(id, cancellationToken);
        if (existing is null || existing.EventType != eventType)
        {
            return NotFound();
        }

        if (!await CanEditAsync(existing.OrganizationId, userId, cancellationToken))
        {
            return Forbid();
        }

        if (dto.OrganizationId != existing.OrganizationId)
        {
            if (await organizations.FindAsync(dto.OrganizationId, cancellationToken) is null)
            {
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Organization {dto.OrganizationId} does not exist.");
            }
            if (!await CanEditAsync(dto.OrganizationId, userId, cancellationToken))
            {
                return Forbid();
            }
        }

        var location = await events.ResolveLocationAsync(dto.CountryId, dto.ProvinceId, dto.MunicipalityId, cancellationToken);
        if (location.Error is not null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: location.Error);
        }

        if (await events.SlugInUseAsync(dto.Slug, id, cancellationToken))
        {
            return SlugInUseProblem();
        }

        try
        {
            if (!await update(location))
            {
                return NotFound();
            }
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugInUseProblem();
        }

        return Ok(await events.FindAsync(id, cancellationToken));
    }

    private ObjectResult SlugInUseProblem() =>
        Problem(statusCode: StatusCodes.Status409Conflict, title: "Another event already uses one of the slugs, in some language.");

    // Checks the race, the categories, the shoes, the distance ids against the edition's current distances (none when
    // creating), and the surfaces: their ids are stored in jsonb without a foreign key
    private async Task<IActionResult?> InvalidRaceReferencesProblemAsync(
        RaceEditionInputDto dto, List<int> currentDistanceIds, CancellationToken cancellationToken)
    {
        var distanceIds = dto.Distances.Where(d => d.Id > 0).Select(d => d.Id!.Value).ToList();
        if (distanceIds.Count != distanceIds.Distinct().Count())
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Each distance id may only be listed once.");
        }
        var foreignDistances = distanceIds.Except(currentDistanceIds).ToList();
        if (foreignDistances.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: $"Distance {string.Join(", ", foreignDistances)} is not one of the race edition's distances.");
        }
        // Removing a distance would otherwise fail on its results' foreign key
        var withResults = await results.FindDistancesWithResultsAsync(currentDistanceIds.Except(distanceIds), cancellationToken);
        if (withResults.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: $"Distance {string.Join(", ", withResults)} has results and can't be removed. Upload an empty list of results for it first.");
        }
        var inChallenges = await challenges.FindDistancesInChallengesAsync(currentDistanceIds.Except(distanceIds), cancellationToken);
        if (inChallenges.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: $"Distance {string.Join(", ", inChallenges)} is part of a challenge and can't be removed.");
        }

        var missingShoes = await equipment.FindMissingShoesAsync(dto.Distances.SelectMany(d => d.Shoes).Select(s => s.ShoeId!.Value), cancellationToken);
        if (missingShoes.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Shoe {string.Join(", ", missingShoes)} does not exist.");
        }

        if (await races.FindAsync(dto.RaceId!.Value, cancellationToken) is null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Race {dto.RaceId} does not exist.");
        }


        var missingCategories = await raceCategories.FindMissingAsync(dto.CategoryIds, cancellationToken);
        if (missingCategories.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Race category {string.Join(", ", missingCategories)} does not exist.");
        }

        var surfaceIds = dto.Distances.SelectMany(d => d.Surfaces).Select(s => s.SurfaceId!.Value);
        var missing = await surfaces.FindMissingAsync(surfaceIds, cancellationToken);
        return missing.Count == 0
            ? null
            : Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Surface {string.Join(", ", missing)} does not exist.");
    }

    // Approved members of any type, or admins
    private async Task<bool> CanEditAsync(int organizationId, int userId, CancellationToken cancellationToken)
    {
        var member = await organizations.FindMemberAsync(organizationId, userId, cancellationToken);
        return member is { Status: MembershipStatus.Approved } || await IsAdminAsync(userId, cancellationToken);
    }

    private async Task<bool> IsAdminAsync(int userId, CancellationToken cancellationToken)
    {
        return await users.FindAsync(userId, cancellationToken) is { Admin: true };
    }

    private static DateTimeOffset ToSwedishTime(DateTime localTime)
    {
        return new DateTimeOffset(localTime, SwedishTime.GetUtcOffset(localTime)).ToUniversalTime();
    }
}
