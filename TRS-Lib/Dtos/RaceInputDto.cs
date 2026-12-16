using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class RaceInputDto
{
    /// <summary>The race's name, without the year, per language, at most 200 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(200)]
    public required LocalizedTextDto Name { get; set; }
}
