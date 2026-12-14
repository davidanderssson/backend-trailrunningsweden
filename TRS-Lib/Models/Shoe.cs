namespace TRS_Lib.Models;

// The shoe's own columns are nullable because all equipment types share the Equipment table.
// The 0-1 ratings go from least to most, e.g. Cushioning 0 = minimal, 1 = maximal.
public class Shoe : Equipment
{
    // Heel-to-toe drop in millimetres
    public int? Drop { get; set; }
    public decimal? GeneralWidth { get; set; }
    public decimal? Cushioning { get; set; }
    public decimal? SoleFlexibility { get; set; }
    public decimal? HeelCounterHardness { get; set; }
    public decimal? ToeBoxWidth { get; set; }
    // How well the shoe suits each surface
    public List<ShoeSurface> Surfaces { get; set; } = [];
    // The race distances the shoe is suited for
    public List<RaceDistanceShoe> DistanceLinks { get; set; } = [];
}
