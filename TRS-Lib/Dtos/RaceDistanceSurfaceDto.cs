namespace TRS_Lib.Dtos;

public class RaceDistanceSurfaceDto
{
    /// <example>3</example>
    public int SurfaceId { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto SurfaceName { get; set; }

    /// <summary>Share of the distance on this surface, from 0 to 1 (0.82 = 82%).</summary>
    /// <example>0.82</example>
    public decimal Percentage { get; set; }
}
