using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// Equipment of all types (shoes, ...). Reading needs only the API key.
// Creating, changing and deleting needs a logged in admin. Each type has its own create and update endpoints.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Equipment")]
public class EquipmentController(IEquipmentRepository equipment, IBrandRepository brands, ISurfaceRepository surfaces) : ControllerBase
{
    /// <summary>Lists equipment, sorted by brand and name.</summary>
    /// <remarks>Both filters are optional and can be combined.</remarks>
    /// <param name="brandId">Only equipment of this brand.</param>
    /// <param name="equipmentType">Only equipment of this type, e.g. "Shoe".</param>
    /// <response code="200">The equipment.</response>
    [HttpGet]
    [ProducesResponseType<List<EquipmentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] int? brandId, [FromQuery] EquipmentType? equipmentType, CancellationToken cancellationToken)
    {
        return Ok(await equipment.ListAsync(brandId, equipmentType, cancellationToken));
    }

    /// <summary>Gets equipment of any type.</summary>
    /// <param name="id">The equipment's id.</param>
    /// <response code="200">The equipment.</response>
    /// <response code="404">The equipment does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EquipmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var found = await equipment.FindAsync(id, cancellationToken);
        return found is null ? NotFound() : Ok(found);
    }

    /// <summary>Gets equipment by its slug.</summary>
    /// <param name="slug">The equipment's slug.</param>
    /// <response code="200">The equipment.</response>
    /// <response code="404">No equipment has that slug.</response>
    [HttpGet("slug/{slug}")]
    [ProducesResponseType<EquipmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var found = await equipment.FindBySlugAsync(slug, cancellationToken);
        return found is null ? NotFound() : Ok(found);
    }

    /// <summary>Finds shoes suited for a distance's surfaces.</summary>
    /// <remarks>
    /// Returns the shoes rated for at least one of the surfaces, best fit first, each with its computed surface fit
    /// from 0 to 1. The fit is the weighted geometric mean of the shoe's suitability for each surface, weighted by the
    /// surface's share: good matches raise it, and a poor match on a sizeable share pulls it down much more than a
    /// plain average would. For example, 80% trail at 0.95 and 20% asphalt at 0.05 gives 0.53, where an average would
    /// give 0.77. Surfaces the shoe isn't rated for count as 0.5; ratedShare tells how much of the distance the shoe's
    /// ratings cover. Needs only the API key.
    /// </remarks>
    /// <response code="200">The shoes, best fit first.</response>
    /// <response code="400">The request body is invalid, or a surface does not exist.</response>
    [HttpPost("shoes/surface-fit")]
    [Consumes("application/json")]
    [ProducesResponseType<List<ShoeSurfaceFitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ShoesBySurfaceFit(ShoeSurfaceFitRequestDto dto, CancellationToken cancellationToken)
    {
        var missing = await surfaces.FindMissingAsync(dto.Surfaces.Select(s => s.SurfaceId!.Value), cancellationToken);
        if (missing.Count > 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Surface {string.Join(", ", missing)} does not exist.");
        }

        var distanceSurfaces = dto.Surfaces.Select(s => (s.SurfaceId!.Value, s.Percentage!.Value)).ToList();
        return Ok(await equipment.ListShoesBySurfaceFitAsync(distanceSurfaces, dto.MinFit, cancellationToken));
    }

    /// <summary>Creates a shoe.</summary>
    /// <response code="201">The shoe was created.</response>
    /// <response code="400">The request body is invalid, or the brand or a surface does not exist.</response>
    /// <response code="409">Other equipment already has that slug.</response>
    [HttpPost("shoes")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<EquipmentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateShoe(ShoeInputDto dto, CancellationToken cancellationToken)
    {
        if (await InvalidShoeReferencesProblemAsync(dto, cancellationToken) is { } problem)
        {
            return problem;
        }

        try
        {
            var created = await equipment.CreateShoeAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugTakenProblem();
        }
    }

    /// <summary>Updates a shoe.</summary>
    /// <param name="id">The shoe's id.</param>
    /// <response code="200">The updated shoe.</response>
    /// <response code="400">The request body is invalid, or the brand or a surface does not exist.</response>
    /// <response code="404">No shoe has that id.</response>
    /// <response code="409">Other equipment already has that slug.</response>
    [HttpPut("shoes/{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<EquipmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateShoe(int id, ShoeInputDto dto, CancellationToken cancellationToken)
    {
        if (await InvalidShoeReferencesProblemAsync(dto, cancellationToken) is { } problem)
        {
            return problem;
        }

        try
        {
            if (!await equipment.UpdateShoeAsync(id, dto, cancellationToken))
            {
                return NotFound();
            }
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return SlugTakenProblem();
        }

        return Ok(await equipment.FindAsync(id, cancellationToken));
    }

    /// <summary>Deletes equipment of any type.</summary>
    /// <remarks>A deleted shoe is also removed from the races it was linked to.</remarks>
    /// <param name="id">The equipment's id.</param>
    /// <response code="204">The equipment was deleted.</response>
    /// <response code="404">The equipment does not exist.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return await equipment.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    private async Task<IActionResult?> MissingBrandProblemAsync(EquipmentInputDto dto, CancellationToken cancellationToken)
    {
        return await brands.FindAsync(dto.BrandId!.Value, cancellationToken) is null
            ? Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Brand {dto.BrandId} does not exist.")
            : null;
    }

    private async Task<IActionResult?> InvalidShoeReferencesProblemAsync(ShoeInputDto dto, CancellationToken cancellationToken)
    {
        if (await MissingBrandProblemAsync(dto, cancellationToken) is { } problem)
        {
            return problem;
        }

        var missing = await surfaces.FindMissingAsync(dto.Surfaces.Select(s => s.SurfaceId!.Value), cancellationToken);
        return missing.Count == 0
            ? null
            : Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Surface {string.Join(", ", missing)} does not exist.");
    }

    private ObjectResult SlugTakenProblem()
    {
        return Problem(statusCode: StatusCodes.Status409Conflict, title: "Other equipment already has that slug.");
    }
}
