using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

public class UploadedMediaDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>1</example>
    public int OrganizationId { get; set; }

    /// <summary>Null when the uploader's account has been deleted.</summary>
    /// <example>3</example>
    public int? UploadedByUserId { get; set; }

    /// <example>2026-12-01T14:30:00+00:00</example>
    public DateTimeOffset UploadedAt { get; set; }

    /// <example>Photo</example>
    public MediaType MediaType { get; set; }

    /// <summary>The file's URL in the bucket.</summary>
    /// <example>https://trs-media.t3.storageapi.dev/organizations/1/3f2b8c1e9d4a4f6b8e2d7c5a1b0f9e8d.jpg</example>
    public required string MediaUrl { get; set; }
}
