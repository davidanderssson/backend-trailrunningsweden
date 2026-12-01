using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceInputDto : EventInputDto
{
    /// <summary>Ids of race categories from GET /racecategory. An update replaces all of them; duplicates are ignored.</summary>
    /// <example>[1, 2]</example>
    [MaxLength(20)]
    public List<int> CategoryIds { get; set; } = [];

    /// <summary>The race's distances, in the order they should be shown. An update replaces all of them.</summary>
    [MaxLength(50)]
    public List<RaceDistanceInputDto> Distances { get; set; } = [];

    /// <summary>The race's own web page.</summary>
    /// <example>https://example.com/race</example>
    [Url, MaxLength(2048)]
    public string? InformationUrl { get; set; }

    /// <summary>Where to sign up for the race.</summary>
    /// <example>https://example.com/race/registration</example>
    [Url, MaxLength(2048)]
    public string? RegistrationUrl { get; set; }

    /// <summary>A description of the race in Markdown. No length limit.</summary>
    /// <example>## Banan\nLöps längs **Höga Kusten-leden**.</example>
    public string? DescriptionMarkdown { get; set; }
}
