namespace TRS_Lib.Models;

public class Race : Event
{
    public int? CategoryId { get; set; }
    public RaceCategory? Category { get; set; }
    public List<RaceDistance> Distances { get; set; } = [];
    public string? InformationUrl { get; set; }
    public string? RegistrationUrl { get; set; }
    public string? DescriptionMarkdown { get; set; }
}
