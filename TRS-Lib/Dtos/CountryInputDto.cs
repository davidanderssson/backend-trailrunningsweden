using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class CountryInputDto
{
    /// <summary>The country's name. Must be unique.</summary>
    /// <example>Sverige</example>
    [Required, MaxLength(100)]
    public required string Name { get; set; }

    /// <summary>Whether the country is shown in the default country list.</summary>
    /// <example>true</example>
    // Nullable so that a missing value is rejected instead of silently hiding the country
    [Required]
    public bool? Display { get; set; }
}
