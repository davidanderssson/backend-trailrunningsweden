using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class ShoeSurfaceFitRequestDto : IValidatableObject
{
    /// <summary>
    /// The distance's surfaces and their shares, as on a race distance. The shares may add up to at most 1 (100%);
    /// if they add up to less, the fit is judged on the surfaces given.
    /// </summary>
    [Required, MinLength(1), MaxLength(20)]
    public List<RaceDistanceSurfaceInputDto> Surfaces { get; set; } = [];

    /// <summary>Only shoes with at least this fit, from 0 to 1. Optional.</summary>
    /// <example>0.5</example>
    [Range(typeof(decimal), "0", "1", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? MinFit { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var total = Surfaces.Sum(s => s.Percentage ?? 0);
        if (total > 1)
        {
            yield return new ValidationResult("The surface percentages may not add up to more than 1 (100%).", [nameof(Surfaces)]);
        }
        if (Surfaces.Count > 0 && total <= 0)
        {
            yield return new ValidationResult("The surface percentages must add up to more than 0.", [nameof(Surfaces)]);
        }
        if (Surfaces.GroupBy(s => s.SurfaceId).Any(g => g.Count() > 1))
        {
            yield return new ValidationResult("Each surface may only be listed once.", [nameof(Surfaces)]);
        }
    }
}
