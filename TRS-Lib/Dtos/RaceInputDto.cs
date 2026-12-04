using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceInputDto
{
    /// <summary>The race's name, without the year.</summary>
    /// <example>Höga Kusten Trail</example>
    [Required, MaxLength(200)]
    public required string Name { get; set; }
}
