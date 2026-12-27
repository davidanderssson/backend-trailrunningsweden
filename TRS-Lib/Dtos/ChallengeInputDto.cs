using System.ComponentModel.DataAnnotations;
using TRS_Lib.Models;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class ChallengeInputDto : IValidatableObject
{
    /// <summary>The name per language, at most 200 characters. Swedish is required.</summary>
    [Required, LocalizedMaxLength(200)]
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Used in URLs, per language. Lowercase letters a-z, digits and single hyphens, at most 200 characters.
    /// Swedish is required. No two challenges may share a slug, in any language.</summary>
    [Required, LocalizedMaxLength(200)]
    [LocalizedRegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "The slug may only contain lowercase letters a-z, digits and single hyphens.")]
    public required LocalizedTextDto Slug { get; set; }

    /// <summary>A description in Markdown per language. No length limit. When set, Swedish is required.</summary>
    public LocalizedTextDto? DescriptionMarkdown { get; set; }

    /// <summary>"Draft" or "Published".</summary>
    /// <example>Published</example>
    [Required]
    public EventStatus? Status { get; set; }

    /// <summary>"Rounds" (do every element; the score is the number of rounds), "Collect" (the score is the number of
    /// different elements done) or "Points" (points from the points scale for the rank in each result).</summary>
    /// <example>Points</example>
    [Required]
    public ChallengeScoringMode? ScoringMode { get; set; }

    /// <summary>Points challenges only, and required there: "Overall", "Gender" or "AgeCategory". With "AgeCategory",
    /// each age category's leaderboard has points from the rank within the category; the overall leaderboard uses the
    /// overall rank.</summary>
    /// <example>Overall</example>
    public ChallengeRankBasis? RankBasis { get; set; }

    /// <summary>Points challenges only: only the participant's best N results count.</summary>
    /// <example>5</example>
    [Range(1, 1000)]
    public int? BestOf { get; set; }

    /// <summary>Points challenges only: points for a rank that isn't in the points scale. Default 0.</summary>
    /// <example>10</example>
    [Range(0, 1000000)]
    public int? ParticipationPoints { get; set; }

    /// <summary>What completes the challenge. Rounds: the rounds needed (default 1). Collect: the elements needed
    /// (default all). Points: the points needed (default none, so nobody completes it).</summary>
    /// <example>1</example>
    [Range(1, 1000000)]
    public int? CompletionTarget { get; set; }

    /// <summary>The year ages are counted in: the age a runner turns that year. Required when there are age categories.</summary>
    /// <example>2027</example>
    [Range(2000, 2100)]
    public int? Season { get; set; }

    /// <summary>Optional: only race editions starting on or after this date (Swedish time) count.</summary>
    /// <example>2027-01-01</example>
    public DateOnly? From { get; set; }

    /// <summary>Optional: only race editions starting on or before this date (Swedish time) count.</summary>
    /// <example>2027-12-31</example>
    public DateOnly? To { get; set; }

    /// <summary>What counts: each element is one race, race edition, distance or province. At least one, at most 500.</summary>
    [Required, MinLength(1), MaxLength(500)]
    public required List<ChallengeElementInputDto> Elements { get; set; }

    /// <summary>Points challenges only, and required there: the points for each rank.</summary>
    [MaxLength(1000)]
    public List<ChallengePointsScaleRowInputDto> PointsScale { get; set; } = [];

    /// <summary>Optional age categories, each with its own leaderboard, in the order to show them. A category with the
    /// id of one of the challenge's current categories updates it and keeps its id; one without an id is added; current
    /// categories that aren't listed are deleted.</summary>
    [MaxLength(50)]
    public List<ChallengeAgeCategoryInputDto> AgeCategories { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From is not null && To is not null && From > To)
        {
            yield return new ValidationResult("From must not be after To.", [nameof(From)]);
        }

        if (Elements.Any(e => e is null) || PointsScale.Any(r => r is null) || AgeCategories.Any(c => c is null))
        {
            yield return new ValidationResult("The lists may not contain null.");
            yield break;
        }

        var keys = Elements.Select(e => (e.RaceId, e.RaceEditionId, e.RaceDistanceId, e.ProvinceId)).ToList();
        if (keys.Count != keys.Distinct().Count())
        {
            yield return new ValidationResult("Each element may only be listed once.", [nameof(Elements)]);
        }

        if (ScoringMode == ChallengeScoringMode.Points)
        {
            if (RankBasis is null)
            {
                yield return new ValidationResult("A points challenge needs a rank basis.", [nameof(RankBasis)]);
            }
            if (PointsScale.Count == 0)
            {
                yield return new ValidationResult("A points challenge needs a points scale.", [nameof(PointsScale)]);
            }
            if (RankBasis == ChallengeRankBasis.AgeCategory && AgeCategories.Count == 0)
            {
                yield return new ValidationResult("Points by rank within the age category need age categories.", [nameof(AgeCategories)]);
            }
        }
        else if (RankBasis is not null || BestOf is not null || ParticipationPoints is not null || PointsScale.Count > 0)
        {
            yield return new ValidationResult("RankBasis, BestOf, ParticipationPoints and PointsScale are only for points challenges.", [nameof(ScoringMode)]);
        }

        if (ScoringMode == ChallengeScoringMode.Collect && CompletionTarget > Elements.Count)
        {
            yield return new ValidationResult("The completion target can't be more than the number of elements.", [nameof(CompletionTarget)]);
        }

        var ranks = PointsScale.Select(r => r.Rank).ToList();
        if (ranks.Count != ranks.Distinct().Count())
        {
            yield return new ValidationResult("Each rank may only be listed once in the points scale.", [nameof(PointsScale)]);
        }

        if (AgeCategories.Count > 0 && Season is null)
        {
            yield return new ValidationResult("A challenge with age categories needs a season.", [nameof(Season)]);
        }
        var categoryIds = AgeCategories.Where(c => c.Id > 0).Select(c => c.Id).ToList();
        if (categoryIds.Count != categoryIds.Distinct().Count())
        {
            yield return new ValidationResult("Each age category id may only be listed once.", [nameof(AgeCategories)]);
        }
    }
}
