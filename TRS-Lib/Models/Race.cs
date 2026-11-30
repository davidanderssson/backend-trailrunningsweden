namespace TRS_Lib.Models;

public class Race : Event
{
    // Free text for now, e.g. "10K, 21K, 42K"
    public string? Distances { get; set; }
    public string? InformationLink { get; set; }
}
