namespace TRS_Lib.Dtos;

public class RaceDistanceDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>The distance in meters.</summary>
    /// <example>66000</example>
    public int DistanceMeters { get; set; }

    /// <summary>Total elevation gain in meters.</summary>
    /// <example>2600</example>
    public int? ElevationGainMeters { get; set; }

    /// <summary>How hard the distance is, from 0 (easiest) to 10 (hardest).</summary>
    /// <example>7</example>
    public int? Difficulty { get; set; }

    /// <summary>What the course is made of.</summary>
    public required List<RaceDistanceSurfaceDto> Surfaces { get; set; }

    /// <summary>A map of the course.</summary>
    public RaceDistanceMapDto? Map { get; set; }

    /// <summary>Shoes suited for the distance, best fit first.</summary>
    public List<RaceDistanceShoeDto> Shoes { get; set; } = [];
}
