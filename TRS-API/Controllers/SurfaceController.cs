using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// The surfaces a race distance can be made of (Stig, Grus, ...). Reading needs only the API key.
// Creating, changing and deleting needs a logged in admin.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Surfaces")]
public class SurfaceController(ISurfaceRepository surfaces) : ControllerBase
{
    /// <summary>Lists surfaces.</summary>
    /// <response code="200">The surfaces, sorted by name.</response>
    [HttpGet]
    [ProducesResponseType<List<SurfaceDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await surfaces.ListAsync(cancellationToken));
    }

    /// <summary>Gets a surface.</summary>
    /// <param name="id">The surface's id.</param>
    /// <response code="200">The surface.</response>
    /// <response code="404">The surface does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<SurfaceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var surface = await surfaces.FindAsync(id, cancellationToken);
        return surface is null ? NotFound() : Ok(surface);
    }

    /// <summary>Creates a surface.</summary>
    /// <response code="201">The surface was created.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="409">A surface with that name already exists.</response>
    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<SurfaceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(SurfaceInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var surface = await surfaces.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = surface.Id }, surface);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A surface with that name already exists.");
        }
    }

    /// <summary>Updates a surface.</summary>
    /// <remarks>Renaming a surface renames it on every race distance that uses it.</remarks>
    /// <param name="id">The surface's id.</param>
    /// <response code="200">The updated surface.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">The surface does not exist.</response>
    /// <response code="409">A surface with that name already exists.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<SurfaceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SurfaceInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var surface = await surfaces.UpdateAsync(id, dto, cancellationToken);
            return surface is null ? NotFound() : Ok(surface);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A surface with that name already exists.");
        }
    }

    /// <summary>Deletes a surface.</summary>
    /// <remarks>A surface that a race distance uses, or that a shoe is rated for, cannot be deleted.</remarks>
    /// <param name="id">The surface's id.</param>
    /// <response code="204">The surface was deleted.</response>
    /// <response code="404">The surface does not exist.</response>
    /// <response code="409">A race distance uses the surface, or a shoe is rated for it.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await surfaces.IsInUseAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A race distance uses the surface, or a shoe is rated for it.");
        }

        return await surfaces.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
