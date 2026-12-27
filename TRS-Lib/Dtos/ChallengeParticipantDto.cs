namespace TRS_Lib.Dtos;

/// <summary>A participant's standing in a challenge, with the progress per element and the place in each age category.</summary>
public class ChallengeParticipantDto : ChallengeLeaderboardEntryDto
{
    /// <summary>Every element of the challenge, including those the participant hasn't done (0 hits).</summary>
    public required List<ChallengeParticipantElementDto> Elements { get; set; }

    /// <summary>The age categories the participant is in.</summary>
    public required List<ChallengeParticipantAgeCategoryDto> AgeCategories { get; set; }
}

public class ChallengeParticipantElementDto
{
    /// <example>1</example>
    public int ElementId { get; set; }

    /// <summary>The number of race editions that counted for the element.</summary>
    /// <example>2</example>
    public int Hits { get; set; }

    /// <summary>Points challenges only: the points from those results, before BestOf.</summary>
    /// <example>190</example>
    public int Points { get; set; }
}

public class ChallengeParticipantAgeCategoryDto
{
    /// <example>3</example>
    public int AgeCategoryId { get; set; }

    /// <summary>The category's name per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <example>300</example>
    public int Score { get; set; }

    /// <example>2</example>
    public int Ranking { get; set; }
}
