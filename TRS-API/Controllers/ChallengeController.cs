using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// Challenges across races, with leaderboards. Reading needs only the API key; creating, changing and deleting needs a
// logged in admin. Standings are calculated in the background a few seconds after results or challenges change.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Challenges")]
public class ChallengeController(IChallengeRepository challenges) : ControllerBase
{
    private const int MaxTake = 1000;

    /// <summary>Lists challenges.</summary>
    /// <response code="200">The challenges, sorted by Swedish name.</response>
    [HttpGet]
    [ProducesResponseType<List<ChallengeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await challenges.ListAsync(cancellationToken));
    }

    /// <summary>Gets a challenge.</summary>
    /// <param name="id">The challenge's id.</param>
    /// <response code="200">The challenge.</response>
    /// <response code="404">No challenge has that id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ChallengeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var challenge = await challenges.FindAsync(id, cancellationToken);
        return challenge is null ? NotFound() : Ok(challenge);
    }

    /// <summary>Gets a challenge by its slug.</summary>
    /// <param name="slug">The challenge's slug in any language.</param>
    /// <response code="200">The challenge.</response>
    /// <response code="404">No challenge has that slug.</response>
    [HttpGet("slug/{slug}")]
    [ProducesResponseType<ChallengeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var challenge = await challenges.FindBySlugAsync(slug, cancellationToken);
        return challenge is null ? NotFound() : Ok(challenge);
    }

    /// <summary>Gets a challenge's leaderboard, overall or for one of its age categories.</summary>
    /// <remarks>
    /// Sorted by place; ties share a place. Without an age category, everyone with a result that counts is listed by
    /// overall place. With one, only the participants in the category, by their place in it.
    /// </remarks>
    /// <param name="id">The challenge's id.</param>
    /// <param name="ageCategoryId">Only this age category of the challenge.</param>
    /// <param name="completedOnly">Only participants who have completed the challenge.</param>
    /// <param name="skip">The number of entries to skip, for paging. Default 0.</param>
    /// <param name="take">The number of entries to return, at most 1000. Default 100.</param>
    /// <response code="200">The leaderboard.</response>
    /// <response code="400">Skip or take is out of range.</response>
    /// <response code="404">No challenge has that id, or the age category isn't one of its categories.</response>
    [HttpGet("{id:int}/leaderboard")]
    [ProducesResponseType<ChallengeLeaderboardDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Leaderboard(
        int id, [FromQuery] int? ageCategoryId, [FromQuery] bool completedOnly = false, [FromQuery] int skip = 0, [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        if (skip < 0 || take < 1 || take > MaxTake)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Skip must be at least 0 and take between 1 and {MaxTake}.");
        }
        if (ageCategoryId is not null && !(await challenges.FindAgeCategoryIdsAsync(id, cancellationToken)).Contains(ageCategoryId.Value))
        {
            return NotFound();
        }

        var leaderboard = await challenges.GetLeaderboardAsync(id, ageCategoryId, completedOnly, skip, take, cancellationToken);
        return leaderboard is null ? NotFound() : Ok(leaderboard);
    }

    /// <summary>Gets a participant's standing in a challenge.</summary>
    /// <remarks>With the progress on every element (e.g. which races are left) and the place in each age category.</remarks>
    /// <param name="id">The challenge's id.</param>
    /// <param name="participantId">The participant's id, e.g. from a result or the leaderboard.</param>
    /// <response code="200">The participant's standing.</response>
    /// <response code="404">No challenge has that id, or the participant has no result that counts in it.</response>
    [HttpGet("{id:int}/participants/{participantId:int}")]
    [ProducesResponseType<ChallengeParticipantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetParticipant(int id, int participantId, CancellationToken cancellationToken)
    {
        var standing = await challenges.FindParticipantAsync(id, participantId, cancellationToken);
        return standing is null ? NotFound() : Ok(standing);
    }

    /// <summary>Creates a challenge.</summary>
    /// <remarks>The standings are calculated in the background within a few seconds.</remarks>
    /// <response code="201">The challenge was created.</response>
    /// <response code="400">The request body is invalid, or a race, race edition, distance or province does not exist.</response>
    /// <response code="409">Another challenge already uses one of the slugs, in some language.</response>
    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<ChallengeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(ChallengeInputDto dto, CancellationToken cancellationToken)
    {
        if (await InvalidProblemAsync(dto, null, cancellationToken) is { } problem)
        {
            return problem;
        }

        try
        {
            var challenge = await challenges.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = challenge.Id }, challenge);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugInUseProblem();
        }
    }

    /// <summary>Updates a challenge.</summary>
    /// <remarks>
    /// Elements that are sent again keep their ids. Age categories with the id of one of the challenge's current
    /// categories are updated and keep their ids; those without an id are added; current categories that aren't listed
    /// are deleted. The standings are calculated again in the background within a few seconds.
    /// </remarks>
    /// <param name="id">The challenge's id.</param>
    /// <response code="200">The updated challenge.</response>
    /// <response code="400">The request body is invalid; a race, race edition, distance or province does not exist; or an age category id isn't one of the challenge's.</response>
    /// <response code="404">No challenge has that id.</response>
    /// <response code="409">Another challenge already uses one of the slugs, in some language.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<ChallengeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, ChallengeInputDto dto, CancellationToken cancellationToken)
    {
        if (await challenges.FindAsync(id, cancellationToken) is null)
        {
            return NotFound();
        }
        if (await InvalidProblemAsync(dto, id, cancellationToken) is { } problem)
        {
            return problem;
        }

        try
        {
            if (!await challenges.UpdateAsync(id, dto, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugInUseProblem();
        }

        return Ok(await challenges.FindAsync(id, cancellationToken));
    }

    /// <summary>Deletes a challenge, with its standings.</summary>
    /// <param name="id">The challenge's id.</param>
    /// <response code="204">The challenge was deleted.</response>
    /// <response code="404">No challenge has that id.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await challenges.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    // Checks what the database can't: the referenced races, editions, distances and provinces, the age category ids
    // (when updating) and the slugs across languages
    private async Task<IActionResult?> InvalidProblemAsync(ChallengeInputDto dto, int? id, CancellationToken cancellationToken)
    {
        if (await challenges.FindMissingReferencesAsync(dto.Elements, cancellationToken) is { } missing)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: missing);
        }

        var categoryIds = dto.AgeCategories.Where(c => c.Id > 0).Select(c => c.Id!.Value).ToList();
        if (categoryIds.Count > 0)
        {
            var current = id is null ? [] : await challenges.FindAgeCategoryIdsAsync(id.Value, cancellationToken);
            var foreign = categoryIds.Except(current).ToList();
            if (foreign.Count > 0)
            {
                return Problem(statusCode: StatusCodes.Status400BadRequest,
                    title: $"Age category {string.Join(", ", foreign)} is not one of the challenge's age categories.");
            }
        }

        return await challenges.SlugInUseAsync(dto.Slug, id, cancellationToken) ? SlugInUseProblem() : null;
    }

    private ObjectResult SlugInUseProblem() =>
        Problem(statusCode: StatusCodes.Status409Conflict, title: "Another challenge already uses one of the slugs, in some language.");
}
