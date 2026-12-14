using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class ShoeSurfaceInputDto
{
    /// <summary>The id of a surface from GET /surface.</summary>
    /// <example>2</example>
    [Required]
    public int? SurfaceId { get; set; }

    /// <summary>How well the shoe suits the surface, from 0 to 1 (0.92 = 92%).</summary>
    /// <example>0.92</example>
    [Required]
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Suitability { get; set; }
}
