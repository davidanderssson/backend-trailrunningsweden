using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

// One shape for all event types; fields that belong to another type are null
public class EventDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>The kind of event, e.g. "Race".</summary>
    /// <example>Race</example>
    public EventType EventType { get; set; }

    /// <example>Höga Kusten Trail</example>
    public required string Name { get; set; }

    /// <example>hoga-kusten-trail-2027</example>
    public required string Slug { get; set; }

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

    /// <summary>Races only.</summary>
    /// <example>21K, 42K, 66K</example>
    public string? Distances { get; set; }

    /// <summary>Races only.</summary>
    /// <example>https://example.com/race</example>
    public string? InformationLink { get; set; }
}
