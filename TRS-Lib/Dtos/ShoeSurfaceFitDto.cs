namespace TRS_Lib.Dtos;

// A shoe and how well it fits the given surfaces
public class ShoeSurfaceFitDto
{
    /// <example>1</example>
    public int ShoeId { get; set; }

    /// <summary>The shoe's name in each language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <example>hoka-speedgoat-6</example>
    public required string Slug { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto BrandName { get; set; }

    /// <summary>Price in SEK.</summary>
    /// <example>1999.00</example>
    public decimal? Price { get; set; }

    /// <example>https://example.com/images/speedgoat-6.jpg</example>
    public string? ImageUrl { get; set; }

    /// <summary>How well the shoe fits the surfaces, from 0 to 1 (0.85 = 85%).</summary>
    /// <example>0.85</example>
    public decimal SurfaceFit { get; set; }

    /// <summary>
    /// How much of the distance, from 0 to 1, is on surfaces the shoe has a rating for. Unrated surfaces count as 0.5.
    /// </summary>
    /// <example>1</example>
    public decimal RatedShare { get; set; }
}
