namespace TRS_Lib.Dtos;

// A shoe suited for a race distance, with enough of the shoe to show it in the race calendar
public class RaceDistanceShoeDto
{
    /// <example>1</example>
    public int ShoeId { get; set; }

    /// <summary>The shoe's name in each language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <example>hoka-speedgoat-6</example>
    public required string Slug { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto BrandName { get; set; }

    /// <example>https://example.com/images/speedgoat-6.jpg</example>
    public string? ImageUrl { get; set; }

    /// <summary>How well the shoe fits the distance's surfaces, from 0 to 1 (0.85 = 85%).</summary>
    /// <example>0.85</example>
    public decimal SurfaceFit { get; set; }
}
