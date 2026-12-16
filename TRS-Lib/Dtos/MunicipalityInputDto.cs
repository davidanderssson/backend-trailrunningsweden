using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class MunicipalityInputDto
{
    /// <summary>Id of the municipality's main province. The country is taken from the province.</summary>
    /// <example>15</example>
    [Range(1, int.MaxValue)]
    public int ProvinceId { get; set; }

    /// <summary>The municipality's name. Must be unique within the province, per language, at most 100 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }
}
