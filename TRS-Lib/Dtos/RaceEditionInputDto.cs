using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceEditionInputDto : EventInputDto
{
    /// <summary>The race this is an edition of, from GET /race.</summary>
    /// <example>1</example>
    [Required, Range(1, int.MaxValue)]
    public int? RaceId { get; set; }

    /// <summary>Ids of race categories from GET /racecategory. An update replaces all of them; duplicates are ignored.</summary>
    /// <example>[1, 2]</example>
    [MaxLength(20)]
    public List<int> CategoryIds { get; set; } = [];

    /// <summary>
    /// The edition's distances, in the order they should be shown. On update, a distance with the id of a current distance
    /// updates it, one without an id is added, and current distances that aren't listed are deleted.
    /// </summary>
    [MaxLength(50)]
    public List<RaceDistanceInputDto> Distances { get; set; } = [];

    /// <summary>The edition's own web page.</summary>
    /// <example>https://example.com/race</example>
    [Url, MaxLength(2048)]
    public string? InformationUrl { get; set; }

    /// <summary>Where to sign up for the edition.</summary>
    /// <example>https://example.com/race/registration</example>
    [Url, MaxLength(2048)]
    public string? RegistrationUrl { get; set; }

    /// <summary>A description of the edition in Markdown. No length limit.</summary>
    /// <example>## Banan\nLöps längs **Höga Kusten-leden**.</example>
    public string? DescriptionMarkdown { get; set; }
}
