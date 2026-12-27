namespace TRS_Lib.Models;

// A challenge across races, e.g. "run four races" or "points for the placings in these distances". Its elements decide
// which results count, its scoring mode how they become a score. The standings (ChallengeParticipant and below) are
// calculated from the results by a background job whenever they're stale, and stored.
public class Challenge
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    // For use in URLs, per language. No two challenges share a slug in any language.
    public required LocalizedText Slug { get; set; }
    public LocalizedText? DescriptionMarkdown { get; set; }
    public EventStatus Status { get; set; }
    public ChallengeScoringMode ScoringMode { get; set; }
    // Points only
    public ChallengeRankBasis? RankBasis { get; set; }
    // Points only: only the participant's N best results count
    public int? BestOf { get; set; }
    // Points only: points for a rank that isn't in the points scale
    public int? ParticipationPoints { get; set; }
    // Rounds: rounds needed (default 1). Collect: elements needed (default all). Points: points needed (default none,
    // so nobody completes it).
    public int? CompletionTarget { get; set; }
    // The year ages are counted in (the age the runner turns that year). Required when there are age categories.
    public int? Season { get; set; }
    // Only results from race editions starting in this period (Swedish dates) count. Both optional.
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public List<ChallengeElement> Elements { get; set; } = [];
    public List<ChallengePointsScaleRow> PointsScale { get; set; } = [];
    public List<ChallengeAgeCategory> AgeCategories { get; set; } = [];

    // Increased by every change that can affect the standings; the standings are stale while it's ahead of
    // StandingsCalculatedVersion. A change during a calculation keeps them stale, so they're calculated again.
    public int StandingsVersion { get; set; } = 1;
    public int StandingsCalculatedVersion { get; set; }
    public DateTimeOffset? StandingsUpdatedAt { get; set; }
    // Stored with the standings
    public int ParticipantCount { get; set; }
    public int CompletedCount { get; set; }
}
