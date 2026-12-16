using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class ProvinceInputDto
{
    /// <summary>Id of the country the province belongs to.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int CountryId { get; set; }

    /// <summary>The province's name. Must be unique within the country, per language, at most 100 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }
}
