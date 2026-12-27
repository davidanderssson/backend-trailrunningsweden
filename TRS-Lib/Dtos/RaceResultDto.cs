using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

public class RaceResultDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>5</example>
    public int RaceDistanceId { get; set; }

    /// <summary>The runner, the same across all race results.</summary>
    /// <example>42</example>
    public int ParticipantId { get; set; }

    /// <example>12</example>
    public int OverallRanking { get; set; }

    /// <example>3</example>
    public int GenderRanking { get; set; }

    /// <example>Anna</example>
    public required string FirstName { get; set; }

    /// <example>Svensson</example>
    public required string LastName { get; set; }

    /// <example>Female</example>
    public Gender Gender { get; set; }

    /// <summary>The runner's birth year. The full birthdate isn't published.</summary>
    /// <example>1988</example>
    public int BirthYear { get; set; }

    /// <summary>ISO 3166-1 alpha-3 country code.</summary>
    /// <example>SWE</example>
    public required string Nationality { get; set; }

    /// <example>1234</example>
    public string? BibNumber { get; set; }

    /// <example>Kramfors</example>
    public string? City { get; set; }

    /// <example>Team Höga Kusten</example>
    public string? Team { get; set; }

    /// <example>Kramfors IK</example>
    public string? Club { get; set; }
}
