namespace TRS_Lib.Dtos;

public class ShoeSurfaceDto
{
    /// <example>2</example>
    public int SurfaceId { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto SurfaceName { get; set; }

    /// <summary>How well the shoe suits the surface, from 0 to 1 (0.92 = 92%).</summary>
    /// <example>0.92</example>
    public decimal Suitability { get; set; }
}
