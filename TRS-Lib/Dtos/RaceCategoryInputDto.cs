using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceCategoryInputDto
{
    /// <summary>The category's name. Must be unique.</summary>
    /// <example>Ultra</example>
    [Required, MaxLength(100)]
    public required string Name { get; set; }
}
