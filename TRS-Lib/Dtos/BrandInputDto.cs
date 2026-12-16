using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class BrandInputDto
{
    /// <summary>The brand's name. Must be unique, per language, at most 100 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Optional URL of the brand's website.</summary>
    /// <example>https://www.hoka.com</example>
    [Url, MaxLength(2048)]
    public string? Url { get; set; }

    /// <summary>Optional URL of the brand's logo.</summary>
    /// <example>https://example.com/logos/hoka.svg</example>
    [Url, MaxLength(2048)]
    public string? LogoUrl { get; set; }
}
