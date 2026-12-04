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

    /// <example>Höga Kusten Trail</example>
    public required string Name { get; set; }

    /// <example>hoga-kusten-trail-2027</example>
    public required string Slug { get; set; }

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

    /// <example>Sverige</example>
    public string? CountryName { get; set; }

    /// <example>22</example>
    public int? ProvinceId { get; set; }

    /// <example>Ångermanland</example>
    public string? ProvinceName { get; set; }

    /// <example>230</example>
    public int? MunicipalityId { get; set; }

    /// <example>Kramfors</example>
    public string? MunicipalityName { get; set; }

    /// <summary>Free text describing where the event takes place.</summary>
    /// <example>Start vid Bollstabruks kyrka</example>
    public string? Location { get; set; }

    /// <summary>Race editions only. The race this is an edition of.</summary>
    /// <example>1</example>
    public int? RaceId { get; set; }

    /// <summary>Race editions only. The name of the race.</summary>
    /// <example>Höga Kusten Trail</example>
    public string? RaceName { get; set; }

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

    /// <summary>Race editions only. A description of the edition in Markdown.</summary>
    /// <example>## Banan\nLöps längs **Höga Kusten-leden**.</example>
    public string? DescriptionMarkdown { get; set; }

    /// <summary>Trips only. Price in SEK.</summary>
    /// <example>4995.00</example>
    public decimal? Price { get; set; }
}
