namespace TRS_Lib.Models;

// Which rank in a result the points of a Points challenge are based on
public enum ChallengeRankBasis
{
    Overall,
    Gender,
    // The rank among the runners on the distance who are in the same age category. Each age category's leaderboard
    // then has its own points; the challenge's overall leaderboard uses the overall rank.
    AgeCategory
}
