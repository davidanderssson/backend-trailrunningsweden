using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class TripInputDto : EventInputDto
{
    /// <summary>Price in SEK, with up to two decimals.</summary>
    /// <example>4995.00</example>
    // Limits are parsed with the invariant culture, so "99999.99" works whatever the server's culture is
    [Range(typeof(decimal), "0", "99999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Price { get; set; }
}
