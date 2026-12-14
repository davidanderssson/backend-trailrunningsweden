namespace TRS_Lib.Models;

// How well a shoe suits a surface
public class ShoeSurface
{
    public int ShoeId { get; set; }
    public Shoe? Shoe { get; set; }
    public int SurfaceId { get; set; }
    public Surface? Surface { get; set; }
    // From 0 to 1, 0.92 = 92% suited
    public decimal Suitability { get; set; }
}
