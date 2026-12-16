using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class RaceCategoryInputDto
{
    /// <summary>The category's name. Must be unique, per language, at most 100 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }
}
