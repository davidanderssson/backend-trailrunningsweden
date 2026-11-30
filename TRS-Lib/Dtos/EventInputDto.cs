using System.ComponentModel.DataAnnotations;
using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

// Fields shared by all event types' create and update requests
public abstract class EventInputDto : IValidatableObject
{
    /// <summary>Id of the organization arranging the event.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int OrganizationId { get; set; }

    /// <example>Höga Kusten Trail</example>
    [Required, MaxLength(200)]
    public required string Name { get; set; }

    /// <summary>Used in URLs. Lowercase letters a-z, digits and single hyphens. Must be unique across all events.</summary>
    /// <example>hoga-kusten-trail-2027</example>
    [Required, MaxLength(200)]
    [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "The slug may only contain lowercase letters a-z, digits and single hyphens.")]
    public required string Slug { get; set; }

    /// <summary>"Draft" or "Published".</summary>
    /// <example>Published</example>
    // Nullable so that a missing value is rejected instead of silently becoming Draft
    [Required]
    public EventStatus? Status { get; set; }

    /// <summary>When the event starts. Any time zone offset; stored as UTC.</summary>
    [Required]
    public DateTimeOffset? StartAt { get; set; }

    /// <summary>When the event ends, for events over more than one day. Must not be before StartAt.</summary>
    public DateTimeOffset? EndAt { get; set; }

    /// <summary>Optional. Filled in from the province or municipality when those are given.</summary>
    /// <example>1</example>
    public int? CountryId { get; set; }

    /// <summary>Optional. Filled in from the municipality when that is given.</summary>
    /// <example>22</example>
    public int? ProvinceId { get; set; }

    /// <summary>Optional.</summary>
    /// <example>230</example>
    public int? MunicipalityId { get; set; }

    /// <summary>Optional free text describing where the event takes place.</summary>
    /// <example>Start vid Bollstabruks kyrka</example>
    [MaxLength(200)]
    public string? Location { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndAt is not null && StartAt is not null && EndAt < StartAt)
        {
            yield return new ValidationResult("EndAt must not be before StartAt.", [nameof(EndAt)]);
        }
    }
}
