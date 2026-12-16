using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

// One shape for all event types; fields that belong to another type are null
public class EventDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>The kind of event, e.g. "RaceEdition".</summary>
    /// <example>RaceEdition</example>
    public EventType EventType { get; set; }

    /// <summary>The name per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>The slug per language.</summary>
    public required LocalizedTextDto Slug { get; set; }

    /// <summary>"Draft" or "Published".</summary>
    /// <example>Published</example>
    public EventStatus Status { get; set; }

    /// <summary>When the event starts (UTC).</summary>
    public DateTimeOffset StartAt { get; set; }

    /// <summary>When the event ends (UTC). Null for one-day events.</summary>
    public DateTimeOffset? EndAt { get; set; }

    /// <example>1</example>
    public int OrganizationId { get; set; }

    /// <example>Trailrunning Sweden</example>
    public required string OrganizationName { get; set; }

    /// <example>1</example>
    public int? CountryId { get; set; }

    /// <summary>Per language.</summary>
    public LocalizedTextDto? CountryName { get; set; }

    /// <example>22</example>
    public int? ProvinceId { get; set; }

    /// <summary>Per language.</summary>
    public LocalizedTextDto? ProvinceName { get; set; }

    /// <example>230</example>
    public int? MunicipalityId { get; set; }

    /// <summary>Per language.</summary>
    public LocalizedTextDto? MunicipalityName { get; set; }

    /// <summary>Free text describing where the event takes place, per language.</summary>
    public LocalizedTextDto? Location { get; set; }

    /// <summary>Race editions only. The race this is an edition of.</summary>
    /// <example>1</example>
    public int? RaceId { get; set; }

    /// <summary>Race editions only. The name of the race, per language.</summary>
    public LocalizedTextDto? RaceName { get; set; }

    /// <summary>Race editions only. The edition's categories, sorted by name.</summary>
    public List<RaceCategoryDto>? Categories { get; set; }

    /// <summary>Race editions only. The edition's distances, in the order they were entered.</summary>
    public List<RaceDistanceDto>? Distances { get; set; }

    /// <summary>Race editions only. The edition's own web page.</summary>
    /// <example>https://example.com/race</example>
    public string? InformationUrl { get; set; }

    /// <summary>Race editions only. Where to sign up for the edition.</summary>
    /// <example>https://example.com/race/registration</example>
    public string? RegistrationUrl { get; set; }

    /// <summary>Race editions only. A description of the edition in Markdown, per language.</summary>
    public LocalizedTextDto? DescriptionMarkdown { get; set; }

    /// <summary>Trips only. Price in SEK.</summary>
    /// <example>4995.00</example>
    public decimal? Price { get; set; }
}
