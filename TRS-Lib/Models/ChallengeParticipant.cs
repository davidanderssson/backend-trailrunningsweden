namespace TRS_Lib.Models;

// A participant's standing in a challenge: everyone with at least one result that counts. Calculated, not edited.
public class ChallengeParticipant
{
    public int ChallengeId { get; set; }
    public Challenge? Challenge { get; set; }
    public int ParticipantId { get; set; }
    public Participant? Participant { get; set; }
    // Rounds, elements or points, depending on the scoring mode
    public int Score { get; set; }
    // From 1; ties share a place
    public int OverallRanking { get; set; }
    public bool Completed { get; set; }
    // The date of the race that completed the challenge
    public DateOnly? CompletedAt { get; set; }
    // The number of race editions that counted
    public int ResultCount { get; set; }
    public List<ChallengeParticipantElement> Elements { get; set; } = [];
    public List<ChallengeAgeCategoryRanking> AgeCategoryRankings { get; set; } = [];
}
