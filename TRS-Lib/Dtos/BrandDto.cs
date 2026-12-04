namespace TRS_Lib.Dtos;

public class BrandDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <example>Hoka</example>
    public required string Name { get; set; }

    /// <example>https://example.com/logos/hoka.svg</example>
    public string? LogoUrl { get; set; }
}
