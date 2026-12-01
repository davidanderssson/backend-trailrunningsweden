using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRS_API.Authorization;
using TRS_API.Extensions;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Repositories;
using TRS_Lib.Services;

namespace TRS_API.Controllers;

// Photos and videos uploaded on behalf of an organization, stored in the S3 bucket.
// Approved members of the organization (or admins) can upload and list its media; only admins can list all media.
[ApiController]
[Route("[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Media")]
public class MediaController(
    IMediaStorage storage,
    IUploadedMediaRepository media,
    IOrganizationRepository organizations,
    IUserRepository users,
    ILogger<MediaController> logger) : ControllerBase
{
    private const long MaxFileSize = 100 * 1024 * 1024;
    private const int PageSize = 20;

    // Content type -> media type and file extension
    private static readonly Dictionary<string, (MediaType Type, string Extension)> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = (MediaType.Photo, ".jpg"),
        ["image/png"] = (MediaType.Photo, ".png"),
        ["image/webp"] = (MediaType.Photo, ".webp"),
        ["image/gif"] = (MediaType.Photo, ".gif"),
        ["image/heic"] = (MediaType.Photo, ".heic"),
        ["video/mp4"] = (MediaType.Video, ".mp4"),
        ["video/quicktime"] = (MediaType.Video, ".mov"),
        ["video/webm"] = (MediaType.Video, ".webm")
    };

    /// <summary>Lists all uploaded media, newest first, 20 at a time.</summary>
    /// <remarks>
    /// Admins only. The URLs point into the private bucket, so they can't be opened without the bucket's credentials.
    /// A page after the last one returns no items.
    /// </remarks>
    /// <param name="page">The page to return, starting at 1.</param>
    /// <response code="200">The page of media.</response>
    /// <response code="400">The page is less than 1.</response>
    [HttpGet]
    [Authorize(Policy = Policies.Admin)]
    [ProducesResponseType<UploadedMediaPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List([FromQuery, Range(1, int.MaxValue)] int page = 1, CancellationToken cancellationToken = default)
    {
        return Ok(await media.ListAsync(null, page, PageSize, cancellationToken));
    }

    /// <summary>Lists an organization's uploaded media, newest first, 20 at a time.</summary>
    /// <remarks>
    /// For approved members of the organization, of any member type, and admins. Photos and videos both.
    /// A page after the last one returns no items.
    /// </remarks>
    /// <param name="organizationId">The organization's id.</param>
    /// <param name="page">The page to return, starting at 1.</param>
    /// <response code="200">The page of media.</response>
    /// <response code="400">The page is less than 1.</response>
    /// <response code="404">The organization does not exist, or the user is not an approved member of it.</response>
    [HttpGet("organization/{organizationId:int}")]
    [ProducesResponseType<UploadedMediaPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListForOrganization(
        int organizationId, [FromQuery, Range(1, int.MaxValue)] int page = 1, CancellationToken cancellationToken = default)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        // Non-members get 404 too, so they can't tell which organizations exist
        if (await organizations.FindAsync(organizationId, cancellationToken) is null || !await IsMemberOrAdminAsync(organizationId, userId, cancellationToken))
        {
            return NotFound();
        }

        return Ok(await media.ListAsync(organizationId, page, PageSize, cancellationToken));
    }

    /// <summary>Uploads a photo or video for an organization.</summary>
    /// <remarks>
    /// Send as multipart/form-data. The media type follows from the file's content type: JPEG, PNG, WebP, GIF and HEIC
    /// images are photos; MP4, QuickTime (.mov) and WebM are videos. At most 100 MB.
    /// </remarks>
    /// <param name="organizationId">The organization the media belongs to.</param>
    /// <param name="file">The photo or video.</param>
    /// <response code="201">The media was uploaded.</response>
    /// <response code="400">The file is missing, empty, too large or of a type that isn't allowed.</response>
    /// <response code="404">The organization does not exist, or the user is not an approved member of it.</response>
    /// <response code="503">File storage is not configured.</response>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSize + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize + 1024 * 1024)]
    [ProducesResponseType<UploadedMediaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Upload([FromForm] int organizationId, IFormFile? file, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        if (file is null || file.Length == 0)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "No file was sent.");
        }
        if (file.Length > MaxFileSize)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The file is larger than 100 MB.");
        }
        if (!AllowedTypes.TryGetValue(file.ContentType, out var allowed))
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Files of type {file.ContentType} can't be uploaded.");
        }

        // Non-members get 404 too, so they can't tell which organizations exist
        if (await organizations.FindAsync(organizationId, cancellationToken) is null || !await IsMemberOrAdminAsync(organizationId, userId, cancellationToken))
        {
            return NotFound();
        }

        if (!storage.IsConfigured)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "File storage is not configured.");
        }

        var key = $"organizations/{organizationId}/{Guid.NewGuid():N}{allowed.Extension}";
        string url;
        await using (var stream = file.OpenReadStream())
        {
            url = await storage.UploadAsync(key, stream, file.ContentType, cancellationToken);
        }

        try
        {
            var created = await media.CreateAsync(new UploadedMedia
            {
                OrganizationId = organizationId,
                UploadedByUserId = userId,
                UploadedAt = DateTimeOffset.UtcNow,
                MediaType = allowed.Type,
                MediaUrl = url
            }, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, created);
        }
        catch
        {
            // Don't leave a file in the bucket that nothing points to
            try
            {
                await storage.DeleteAsync(key, CancellationToken.None);
            }
            catch (Exception deleteException)
            {
                logger.LogWarning(deleteException, "Could not delete {Key} from the bucket after the database save failed", key);
            }
            throw;
        }
    }

    // Approved members of any type, or admins
    private async Task<bool> IsMemberOrAdminAsync(int organizationId, int userId, CancellationToken cancellationToken)
    {
        var member = await organizations.FindMemberAsync(organizationId, userId, cancellationToken);
        return member is { Status: MembershipStatus.Approved } || await users.FindAsync(userId, cancellationToken) is { Admin: true };
    }
}
