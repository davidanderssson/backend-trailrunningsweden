namespace TRS_Lib.Models;

// Base class for all equipment types. Every type is stored in the same Equipment table,
// with an EquipmentType column telling which type each row is (table-per-hierarchy).
public abstract class Equipment
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    // Unique across all equipment and types, for use in URLs. Set by the client, not generated.
    public required string Slug { get; set; }
    // In SEK
    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }
    public LocalizedText? ShortDescriptionMarkdown { get; set; }
    public LocalizedText? DescriptionMarkdown { get; set; }
}
