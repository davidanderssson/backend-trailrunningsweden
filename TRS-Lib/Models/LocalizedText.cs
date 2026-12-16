namespace TRS_Lib.Models;

// A text in several languages, stored as jsonb in the owning row's column.
// Swedish is the default language and always set; the others are null until translated.
public class LocalizedText
{
    public required string Sv { get; set; }
    public string? En { get; set; }
    public string? Da { get; set; }
    public string? No { get; set; }
    public string? Fi { get; set; }
}
