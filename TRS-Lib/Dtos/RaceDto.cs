namespace TRS_Lib.Dtos;

public class RaceDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }
}
