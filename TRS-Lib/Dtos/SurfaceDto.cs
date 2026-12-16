namespace TRS_Lib.Dtos;

public class SurfaceDto
{
    /// <example>3</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }
}
