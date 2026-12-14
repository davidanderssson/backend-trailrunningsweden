using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceDistanceSurfaceInputDto
{
    /// <summary>The id of a surface from GET /surface.</summary>
    /// <example>3</example>
    [Required]
    public int? SurfaceId { get; set; }

    /// <summary>Share of the distance on this surface, from 0 to 1 (0.82 = 82%).</summary>
    /// <example>0.82</example>
    [Required]
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Percentage { get; set; }
}
