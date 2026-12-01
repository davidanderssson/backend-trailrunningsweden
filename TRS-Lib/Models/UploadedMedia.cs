namespace TRS_Lib.Models;

// A photo or video uploaded on behalf of an organization
public class UploadedMedia
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public Organization? Organization { get; set; }
    // Null when the uploader's account has been deleted; the media stays with the organization
    public int? UploadedByUserId { get; set; }
    public User? UploadedBy { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
    public MediaType MediaType { get; set; }
    public required string MediaUrl { get; set; }
}
