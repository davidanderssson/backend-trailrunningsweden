using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// The categories a race can have (Distans, Ultra, ...). Reading needs only the API key.
// Creating, changing and deleting needs a logged in admin.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Race categories")]
public class RaceCategoryController(IRaceCategoryRepository categories) : ControllerBase
{
    /// <summary>Lists race categories.</summary>
    /// <response code="200">The race categories, sorted by name.</response>
    [HttpGet]
    [ProducesResponseType<List<RaceCategoryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await categories.ListAsync(cancellationToken));
    }

    /// <summary>Gets a race category.</summary>
    /// <param name="id">The race category's id.</param>
    /// <response code="200">The race category.</response>
    /// <response code="404">The race category does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<RaceCategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var category = await categories.FindAsync(id, cancellationToken);
        return category is null ? NotFound() : Ok(category);
    }

    /// <summary>Creates a race category.</summary>
    /// <response code="201">The race category was created.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="409">A race category with that name already exists.</response>
    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<RaceCategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(RaceCategoryInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var category = await categories.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = category.Id }, category);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A race category with that name already exists.");
        }
    }

    /// <summary>Updates a race category.</summary>
    /// <remarks>Renaming a race category renames it on every race that has it.</remarks>
    /// <param name="id">The race category's id.</param>
    /// <response code="200">The updated race category.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">The race category does not exist.</response>
    /// <response code="409">A race category with that name already exists.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<RaceCategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, RaceCategoryInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var category = await categories.UpdateAsync(id, dto, cancellationToken);
            return category is null ? NotFound() : Ok(category);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A race category with that name already exists.");
        }
    }

    /// <summary>Deletes a race category.</summary>
    /// <remarks>A race category that a race has cannot be deleted.</remarks>
    /// <param name="id">The race category's id.</param>
    /// <response code="204">The race category was deleted.</response>
    /// <response code="404">The race category does not exist.</response>
    /// <response code="409">A race has the race category.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await categories.IsInUseAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A race has the race category.");
        }

        return await categories.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
