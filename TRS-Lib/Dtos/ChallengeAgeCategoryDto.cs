using TRS_Lib.Models;

namespace TRS_Lib.Dtos;

public class ChallengeAgeCategoryDto
{
    /// <example>3</example>
    public int Id { get; set; }

    /// <summary>The name per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Null for all genders.</summary>
    /// <example>Female</example>
    public Gender? Gender { get; set; }

    /// <summary>The lowest age, included (the age turned in the season). Null for no limit.</summary>
    /// <example>40</example>
    public int? MinAge { get; set; }

    /// <summary>The highest age, included. Null for no limit.</summary>
    /// <example>44</example>
    public int? MaxAge { get; set; }
}
