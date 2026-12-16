using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class CountryInputDto
{
    /// <summary>The country's name. Must be unique, per language, at most 100 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Whether the country is shown in the default country list.</summary>
    /// <example>true</example>
    // Nullable so that a missing value is rejected instead of silently hiding the country
    [Required]
    public bool? Display { get; set; }
}
