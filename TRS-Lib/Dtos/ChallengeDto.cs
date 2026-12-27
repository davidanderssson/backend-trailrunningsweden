using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

public class ChallengeDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>The name per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>The slug per language.</summary>
    public required LocalizedTextDto Slug { get; set; }

    /// <summary>A description in Markdown per language.</summary>
    public LocalizedTextDto? DescriptionMarkdown { get; set; }

    /// <example>Published</example>
    public EventStatus Status { get; set; }

    /// <example>Points</example>
    public ChallengeScoringMode ScoringMode { get; set; }

    /// <summary>Points challenges only.</summary>
    /// <example>Overall</example>
    public ChallengeRankBasis? RankBasis { get; set; }

    /// <summary>Points challenges only: only the best N results count.</summary>
    /// <example>5</example>
    public int? BestOf { get; set; }

    /// <summary>Points challenges only: points for a rank that isn't in the points scale.</summary>
    /// <example>10</example>
    public int? ParticipationPoints { get; set; }

    /// <summary>What completes the challenge, as set (rounds, elements or points). Null means the default.</summary>
    /// <example>1</example>
    public int? CompletionTarget { get; set; }

    /// <summary>The year ages are counted in.</summary>
    /// <example>2027</example>
    public int? Season { get; set; }

    /// <example>2027-01-01</example>
    public DateOnly? From { get; set; }

    /// <example>2027-12-31</example>
    public DateOnly? To { get; set; }

    public required List<ChallengeElementDto> Elements { get; set; }

    /// <summary>Points challenges only, by rank.</summary>
    public required List<ChallengePointsScaleRowDto> PointsScale { get; set; }

    /// <summary>In the order they were entered.</summary>
    public required List<ChallengeAgeCategoryDto> AgeCategories { get; set; }

    /// <summary>The number of participants with at least one result that counts.</summary>
    /// <example>312</example>
    public int ParticipantCount { get; set; }

    /// <summary>The number of participants who have completed the challenge.</summary>
    /// <example>47</example>
    public int CompletedCount { get; set; }

    /// <summary>When the standings were last calculated. Null before the first calculation.</summary>
    public DateTimeOffset? StandingsUpdatedAt { get; set; }

    /// <summary>Whether a change (e.g. imported results) isn't in the standings yet. They're updated within seconds.</summary>
    /// <example>false</example>
    public bool StandingsPending { get; set; }
}
