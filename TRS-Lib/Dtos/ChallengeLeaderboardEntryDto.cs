using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

public class ChallengeLeaderboardEntryDto
{
    /// <example>42</example>
    public int ParticipantId { get; set; }

    /// <example>Anna</example>
    public required string FirstName { get; set; }

    /// <example>Svensson</example>
    public required string LastName { get; set; }

    /// <example>Female</example>
    public Gender Gender { get; set; }

    /// <example>1985</example>
    public int BirthYear { get; set; }

    /// <summary>Rounds, elements or points, depending on the scoring mode.</summary>
    /// <example>280</example>
    public int Score { get; set; }

    /// <summary>The place among all participants, from 1. Ties share a place.</summary>
    /// <example>12</example>
    public int OverallRanking { get; set; }

    /// <summary>The score in the age category asked for. Differs from Score only in points challenges based on the rank
    /// within the age category. Null without an age category.</summary>
    /// <example>300</example>
    public int? AgeGroupScore { get; set; }

    /// <summary>The place in the age category asked for, from 1. Null without an age category.</summary>
    /// <example>2</example>
    public int? AgeGroupRanking { get; set; }

    /// <example>true</example>
    public bool Completed { get; set; }

    /// <summary>The date of the race that completed the challenge.</summary>
    /// <example>2027-08-14</example>
    public DateOnly? CompletedAt { get; set; }

    /// <summary>The number of race editions that counted.</summary>
    /// <example>4</example>
    public int ResultCount { get; set; }
}
