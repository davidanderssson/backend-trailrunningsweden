using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

// All equipment types share this DTO; fields that only some types have are null for the others
public class EquipmentDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>Shoe</example>
    public EquipmentType EquipmentType { get; set; }

    /// <summary>The name in each language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <example>hoka-speedgoat-6</example>
    public required string Slug { get; set; }

    /// <summary>Price in SEK.</summary>
    /// <example>1999.00</example>
    public decimal? Price { get; set; }

    /// <example>https://example.com/images/speedgoat-6.jpg</example>
    public string? ImageUrl { get; set; }

    /// <example>1</example>
    public int BrandId { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto BrandName { get; set; }

    /// <summary>A short description in Markdown per language, e.g. for lists.</summary>
    public LocalizedTextDto? ShortDescriptionMarkdown { get; set; }

    /// <summary>The full description in Markdown per language.</summary>
    public LocalizedTextDto? DescriptionMarkdown { get; set; }

    /// <summary>Shoes only. Heel-to-toe drop in millimetres.</summary>
    /// <example>5</example>
    public int? Drop { get; set; }

    /// <summary>Shoes only. General width, from 0 (narrow) to 1 (wide).</summary>
    /// <example>0.5</example>
    public decimal? GeneralWidth { get; set; }

    /// <summary>Shoes only. Cushioning, from 0 (minimal) to 1 (maximal).</summary>
    /// <example>0.8</example>
    public decimal? Cushioning { get; set; }

    /// <summary>Shoes only. Sole flexibility, from 0 (stiff) to 1 (flexible).</summary>
    /// <example>0.3</example>
    public decimal? SoleFlexibility { get; set; }

    /// <summary>Shoes only. Heel counter hardness, from 0 (soft) to 1 (hard).</summary>
    /// <example>0.6</example>
    public decimal? HeelCounterHardness { get; set; }

    /// <summary>Shoes only. Toe box width, from 0 (narrow) to 1 (wide).</summary>
    /// <example>0.7</example>
    public decimal? ToeBoxWidth { get; set; }

    /// <summary>Shoes only. How well the shoe suits each surface, best suited first.</summary>
    public List<ShoeSurfaceDto>? Surfaces { get; set; }
}
