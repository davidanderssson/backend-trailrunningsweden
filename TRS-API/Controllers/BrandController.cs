using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Repositories;

namespace TRS_API.Controllers;

// Equipment brands (Hoka, Salomon, ...). Reading needs only the API key.
// Creating, changing and deleting needs a logged in admin.
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Tags("Brands")]
public class BrandController(IBrandRepository brands) : ControllerBase
{
    /// <summary>Lists brands.</summary>
    /// <response code="200">The brands, sorted by name.</response>
    [HttpGet]
    [ProducesResponseType<List<BrandDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await brands.ListAsync(cancellationToken));
    }

    /// <summary>Gets a brand.</summary>
    /// <param name="id">The brand's id.</param>
    /// <response code="200">The brand.</response>
    /// <response code="404">The brand does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<BrandDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var brand = await brands.FindAsync(id, cancellationToken);
        return brand is null ? NotFound() : Ok(brand);
    }

    /// <summary>Creates a brand.</summary>
    /// <response code="201">The brand was created.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="409">A brand with that name already exists.</response>
    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<BrandDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(BrandInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var brand = await brands.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = brand.Id }, brand);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A brand with that name already exists.");
        }
    }

    /// <summary>Updates a brand.</summary>
    /// <param name="id">The brand's id.</param>
    /// <response code="200">The updated brand.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">The brand does not exist.</response>
    /// <response code="409">A brand with that name already exists.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [Consumes("application/json")]
    [ProducesResponseType<BrandDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, BrandInputDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var brand = await brands.UpdateAsync(id, dto, cancellationToken);
            return brand is null ? NotFound() : Ok(brand);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "A brand with that name already exists.");
        }
    }

    /// <summary>Deletes a brand.</summary>
    /// <remarks>A brand that any equipment has cannot be deleted.</remarks>
    /// <param name="id">The brand's id.</param>
    /// <response code="204">The brand was deleted.</response>
    /// <response code="404">The brand does not exist.</response>
    /// <response code="409">Equipment of the brand exists.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await brands.IsInUseAsync(id, cancellationToken))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Equipment of the brand exists.");
        }

        return await brands.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
