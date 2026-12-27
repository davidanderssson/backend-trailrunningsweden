namespace TRS_Lib.Dtos;

public class ChallengeElementDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>1</example>
    public int? RaceId { get; set; }

    /// <example>null</example>
    public int? RaceEditionId { get; set; }

    /// <example>null</example>
    public int? RaceDistanceId { get; set; }

    /// <example>null</example>
    public int? ProvinceId { get; set; }

    /// <summary>The name of the race, race edition, distance or province, per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Distances only: the name of the distance's race edition, per language.</summary>
    public LocalizedTextDto? RaceEditionName { get; set; }
}
