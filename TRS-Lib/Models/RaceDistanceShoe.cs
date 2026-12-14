namespace TRS_Lib.Models;

// A shoe suited for a race distance, shown in the race calendar, with how well the shoe fits the distance's surfaces
public class RaceDistanceShoe
{
    public int RaceDistanceId { get; set; }
    public RaceDistance? RaceDistance { get; set; }
    public int ShoeId { get; set; }
    public Shoe? Shoe { get; set; }
    // From 0 to 1, 0.85 = 85%
    public decimal SurfaceFit { get; set; }
}
