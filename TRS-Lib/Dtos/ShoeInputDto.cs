using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

// The 0-1 ratings are optional and may have up to four decimals
public class ShoeInputDto : EquipmentInputDto, IValidatableObject
{
    /// <summary>Heel-to-toe drop in millimetres.</summary>
    /// <example>5</example>
    [Range(0, 30)]
    public int? Drop { get; set; }

    /// <summary>General width, from 0 (narrow) to 1 (wide).</summary>
    /// <example>0.5</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? GeneralWidth { get; set; }

    /// <summary>Cushioning, from 0 (minimal) to 1 (maximal).</summary>
    /// <example>0.8</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Cushioning { get; set; }

    /// <summary>Sole flexibility, from 0 (stiff) to 1 (flexible).</summary>
    /// <example>0.3</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? SoleFlexibility { get; set; }

    /// <summary>Heel counter hardness, from 0 (soft) to 1 (hard).</summary>
    /// <example>0.6</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? HeelCounterHardness { get; set; }

    /// <summary>Toe box width, from 0 (narrow) to 1 (wide).</summary>
    /// <example>0.7</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? ToeBoxWidth { get; set; }

    /// <summary>How well the shoe suits each surface. An update replaces all of them. Each surface may be listed once.</summary>
    [MaxLength(50)]
    public List<ShoeSurfaceInputDto> Surfaces { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Surfaces.GroupBy(s => s.SurfaceId).Any(g => g.Count() > 1))
        {
            yield return new ValidationResult("Each surface may only be listed once.", [nameof(Surfaces)]);
        }
    }
}
