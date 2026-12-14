using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceDistanceMapDto
{
    /// <summary>A link that can be embedded in an iframe, e.g. from Strava or Komoot.</summary>
    /// <example>https://www.komoot.com/tour/123456/embed</example>
    [Url, MaxLength(2048)]
    public string? EmbedUrl { get; set; }
}
