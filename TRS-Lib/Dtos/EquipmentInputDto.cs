using System.ComponentModel.DataAnnotations;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

// Fields shared by all equipment types' create and update requests
public abstract class EquipmentInputDto
{
    /// <summary>The name in each language, at most 200 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(200)]
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Used in URLs. Lowercase letters a-z, digits and single hyphens. Must be unique across all equipment.</summary>
    /// <example>hoka-speedgoat-6</example>
    [Required, MaxLength(200)]
    [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "The slug may only contain lowercase letters a-z, digits and single hyphens.")]
    public required string Slug { get; set; }

    /// <summary>Price in SEK, with up to two decimals.</summary>
    /// <example>1999.00</example>
    // Limits are parsed with the invariant culture, so "99999.99" works whatever the server's culture is
    [Range(typeof(decimal), "0", "99999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Price { get; set; }

    /// <example>https://example.com/images/speedgoat-6.jpg</example>
    [Url, MaxLength(2048)]
    public string? ImageUrl { get; set; }

    /// <summary>The id of a brand from GET /brand.</summary>
    /// <example>1</example>
    [Required, Range(1, int.MaxValue)]
    public int? BrandId { get; set; }

    /// <summary>A short description in Markdown per language, e.g. for lists. No length limit. When set, Swedish is required.</summary>
    public LocalizedTextDto? ShortDescriptionMarkdown { get; set; }

    /// <summary>The full description in Markdown per language. No length limit. When set, Swedish is required.</summary>
    public LocalizedTextDto? DescriptionMarkdown { get; set; }
}
