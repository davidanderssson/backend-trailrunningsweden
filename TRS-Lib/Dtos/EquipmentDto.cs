using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

// All equipment types share this DTO; fields that only some types have are null for the others
public class EquipmentDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>Shoe</example>
    public EquipmentType EquipmentType { get; set; }

    /// <example>Speedgoat 6</example>
    public required string Name { get; set; }

    /// <example>hoka-speedgoat-6</example>
    public required string Slug { get; set; }

    /// <summary>Price in SEK.</summary>
    /// <example>1999.00</example>
    public decimal? Price { get; set; }

    /// <example>https://example.com/images/speedgoat-6.jpg</example>
    public string? ImageUrl { get; set; }

    /// <example>1</example>
    public int BrandId { get; set; }

    /// <example>Hoka</example>
    public required string BrandName { get; set; }

    /// <summary>A short description in Markdown, e.g. for lists.</summary>
    /// <example>Dämpad terrängsko med **Vibram**-sula.</example>
    public string? ShortDescriptionMarkdown { get; set; }

    /// <summary>The full description in Markdown.</summary>
    /// <example>## Passform\nRymlig tåbox.</example>
    public string? DescriptionMarkdown { get; set; }

    /// <summary>Shoes only. Heel-to-toe drop in millimetres.</summary>
    /// <example>5</example>
    public int? Drop { get; set; }
}
