using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class ChallengePointsScaleRowInputDto
{
    /// <example>1</example>
    [Required, Range(1, 100000)]
    public int? Rank { get; set; }

    /// <example>100</example>
    [Required, Range(0, 1000000)]
    public int? Points { get; set; }
}
