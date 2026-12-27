namespace TRS_Lib.Models;

// A leaderboard within a challenge, e.g. "K40": women aged 40-44 in the challenge's season. Categories may overlap.
public class ChallengeAgeCategory
{
    public int Id { get; set; }
    public int ChallengeId { get; set; }
    public Challenge? Challenge { get; set; }
    public required LocalizedText Name { get; set; }
    // Null for all genders
    public Gender? Gender { get; set; }
    // The age the participant turns in the challenge's season, both limits included. Null for no limit.
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    // Where the category is shown among the challenge's categories, from 0
    public int Position { get; set; }
}
