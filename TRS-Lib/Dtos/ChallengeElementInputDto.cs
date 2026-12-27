using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

/// <summary>Exactly one of the ids must be set.</summary>
public class ChallengeElementInputDto : IValidatableObject
{
    /// <summary>A race: any distance of any of its editions counts.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int? RaceId { get; set; }

    /// <summary>A race edition: any of its distances counts.</summary>
    /// <example>2</example>
    [Range(1, int.MaxValue)]
    public int? RaceEditionId { get; set; }

    /// <summary>A distance of a race edition.</summary>
    /// <example>5</example>
    [Range(1, int.MaxValue)]
    public int? RaceDistanceId { get; set; }

    /// <summary>A province: race editions with this province count.</summary>
    /// <example>22</example>
    [Range(1, int.MaxValue)]
    public int? ProvinceId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (new[] { RaceId, RaceEditionId, RaceDistanceId, ProvinceId }.Count(id => id is not null) != 1)
        {
            yield return new ValidationResult("Exactly one of RaceId, RaceEditionId, RaceDistanceId and ProvinceId must be set.");
        }
    }
}
