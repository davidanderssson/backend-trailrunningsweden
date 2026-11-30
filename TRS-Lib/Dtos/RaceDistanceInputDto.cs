using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class RaceDistanceInputDto : IValidatableObject
{
    /// <example>Ultra 66K</example>
    [Required, MaxLength(100)]
    public required string Name { get; set; }

    /// <summary>The distance in meters.</summary>
    /// <example>66000</example>
    [Required, Range(1, 1_000_000)]
    public int? DistanceMeters { get; set; }

    /// <summary>Total elevation gain in meters.</summary>
    /// <example>2600</example>
    [Range(0, 100_000)]
    public int? ElevationGainMeters { get; set; }

    /// <summary>How hard the distance is, from 0 (easiest) to 10 (hardest).</summary>
    /// <example>7</example>
    [Range(0, 10)]
    public int? Difficulty { get; set; }

    /// <summary>What the course is made of. The percentages may not add up to more than 1 (100%).</summary>
    [MaxLength(20)]
    public List<RaceSurfaceInputDto> Surfaces { get; set; } = [];

    /// <summary>A map of the course.</summary>
    public RaceMapDto? Map { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Surfaces.Sum(s => s.Percentage ?? 0) > 1)
        {
            yield return new ValidationResult("The surface percentages may not add up to more than 1 (100%).", [nameof(Surfaces)]);
        }
        if (Surfaces.GroupBy(s => s.SurfaceId).Any(g => g.Count() > 1))
        {
            yield return new ValidationResult("Each surface may only be listed once per distance.", [nameof(Surfaces)]);
        }
    }
}
