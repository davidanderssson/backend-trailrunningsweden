namespace TRS_Lib.Dtos;

public class RaceCategoryDto
{
    /// <example>2</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }
}
