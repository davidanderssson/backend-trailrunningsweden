namespace TRS_Lib.Dtos;

public class BrandDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>The brand's website.</summary>
    /// <example>https://www.hoka.com</example>
    public string? Url { get; set; }

    /// <example>https://example.com/logos/hoka.svg</example>
    public string? LogoUrl { get; set; }
}
