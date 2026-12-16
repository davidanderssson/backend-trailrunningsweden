namespace TRS_Lib.Models;

public class Brand
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    public string? Url { get; set; }
    public string? LogoUrl { get; set; }
}
