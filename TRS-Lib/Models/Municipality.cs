namespace TRS_Lib.Models;

public class Municipality
{
    public int Id { get; set; }
    // The main province (for Swedish kommuner, the landskap that contains the seat). Events located only by
    // municipality get this province.
    public int ProvinceId { get; set; }
    public Province? Province { get; set; }
    // All provinces the municipality belongs to, including the main one, e.g. Nacka is in Södermanland and Stockholm
    public List<MunicipalityProvince> ProvinceLinks { get; set; } = [];
    // Same country as the province; stored here too so municipalities can be listed per country directly
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public required LocalizedText Name { get; set; }
}
