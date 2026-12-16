namespace TRS_Lib.Models;

// One edition of a race, e.g. Höga Kusten Trail 2027. Stored in the Events table.
public class RaceEdition : Event
{
    public int RaceId { get; set; }
    public Race? Race { get; set; }
    public List<RaceCategoryLink> CategoryLinks { get; set; } = [];
    public List<RaceDistance> Distances { get; set; } = [];
    public string? InformationUrl { get; set; }
    public string? RegistrationUrl { get; set; }
    public LocalizedText? DescriptionMarkdown { get; set; }
}
