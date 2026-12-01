namespace TRS_Lib.Models;

public class Race : Event
{
    public List<RaceCategoryLink> CategoryLinks { get; set; } = [];
    public List<RaceDistance> Distances { get; set; } = [];
    public string? InformationUrl { get; set; }
    public string? RegistrationUrl { get; set; }
    public string? DescriptionMarkdown { get; set; }
}
