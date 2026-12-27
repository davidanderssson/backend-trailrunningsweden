namespace TRS_Lib.Dtos;

public class ChallengeLeaderboardDto
{
    /// <summary>The number of entries in the whole leaderboard (with the filters), for paging.</summary>
    /// <example>312</example>
    public int Total { get; set; }

    /// <summary>When the standings were last calculated.</summary>
    public DateTimeOffset? StandingsUpdatedAt { get; set; }

    /// <summary>Whether a change isn't in the standings yet.</summary>
    /// <example>false</example>
    public bool StandingsPending { get; set; }

    public required List<ChallengeLeaderboardEntryDto> Entries { get; set; }
}
