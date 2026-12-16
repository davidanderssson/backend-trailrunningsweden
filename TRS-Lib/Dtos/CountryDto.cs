namespace TRS_Lib.Dtos;

public class CountryDto
{
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Whether the country is shown in the default country list.</summary>
    /// <example>true</example>
    public bool Display { get; set; }
}
