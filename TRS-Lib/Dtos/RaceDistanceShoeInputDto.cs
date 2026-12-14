using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceDistanceShoeInputDto
{
    /// <summary>The id of a shoe from GET /equipment?equipmentType=Shoe.</summary>
    /// <example>1</example>
    [Required]
    public int? ShoeId { get; set; }

    /// <summary>How well the shoe fits the distance's surfaces, from 0 to 1 (0.85 = 85%).</summary>
    /// <example>0.85</example>
    [Required]
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? SurfaceFit { get; set; }
}
