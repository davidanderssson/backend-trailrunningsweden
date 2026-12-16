using System.ComponentModel.DataAnnotations;
using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

/// <summary>A text in several languages. Swedish is required; the other languages are null until translated.</summary>
public class LocalizedTextDto
{
    /// <summary>Swedish. Required, and used when the wanted language is missing.</summary>
    /// <example>Dämpad terrängsko</example>
    [Required]
    public required string Sv { get; set; }

    /// <summary>English.</summary>
    /// <example>Cushioned trail shoe</example>
    public string? En { get; set; }

    /// <summary>Danish.</summary>
    /// <example>Dæmpet trailsko</example>
    public string? Da { get; set; }

    /// <summary>Norwegian.</summary>
    /// <example>Dempet terrengsko</example>
    public string? No { get; set; }

    /// <summary>Finnish.</summary>
    /// <example>Vaimennettu polkujuoksukenkä</example>
    public string? Fi { get; set; }

    public IEnumerable<string?> AllValues() => [Sv, En, Da, No, Fi];

    // Empty translations are stored as missing
    public LocalizedText ToModel() => new()
    {
        Sv = Sv,
        En = NullIfBlank(En),
        Da = NullIfBlank(Da),
        No = NullIfBlank(No),
        Fi = NullIfBlank(Fi)
    };

    public static LocalizedTextDto? From(LocalizedText? text) => text is null ? null : new()
    {
        Sv = text.Sv,
        En = text.En,
        Da = text.Da,
        No = text.No,
        Fi = text.Fi
    };

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
