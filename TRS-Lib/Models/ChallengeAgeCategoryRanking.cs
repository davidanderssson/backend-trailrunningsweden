namespace TRS_Lib.Models;

// A participant's place in one of a challenge's age categories. Calculated, not edited.
public class ChallengeAgeCategoryRanking
{
    public int ChallengeAgeCategoryId { get; set; }
    public ChallengeAgeCategory? ChallengeAgeCategory { get; set; }
    public int ParticipantId { get; set; }
    public int ChallengeId { get; set; }
    public ChallengeParticipant? ChallengeParticipant { get; set; }
    // The same as the overall score, except in Points challenges based on the rank within the age category
    public int Score { get; set; }
    // From 1 within the category; ties share a place
    public int Ranking { get; set; }
}
