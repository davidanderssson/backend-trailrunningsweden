namespace TRS_Lib.Dtos;

public class MunicipalityDto
{
    /// <example>32</example>
    public int Id { get; set; }

    /// <summary>The main province. For Swedish municipalities, the landskap that contains the seat.</summary>
    /// <example>14</example>
    public int ProvinceId { get; set; }

    /// <summary>Every province the municipality belongs to, including the main one.</summary>
    /// <example>[14, 27]</example>
    public required List<int> ProvinceIds { get; set; }

    /// <example>1</example>
    public int CountryId { get; set; }

    /// <summary>Per language.</summary>
    public required LocalizedTextDto Name { get; set; }
}
