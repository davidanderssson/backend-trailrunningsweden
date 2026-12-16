namespace TRS_Lib.Models;

public class RaceDistance
{
    public int Id { get; set; }
    public int RaceEditionId { get; set; }
    public RaceEdition? RaceEdition { get; set; }
    // Where the distance is shown among the edition's distances, from 0
    public int Position { get; set; }
    public required LocalizedText Name { get; set; }
    public int DistanceMeters { get; set; }
    public int? ElevationGainMeters { get; set; }
    public int? Difficulty { get; set; }
    // Stored as jsonb. SurfaceId has no foreign key, so the API checks that the surfaces exist.
    public List<RaceDistanceSurface> Surfaces { get; set; } = [];
    // Stored as jsonb
    public RaceDistanceMap? Map { get; set; }
    // Shoes suited for the distance
    public List<RaceDistanceShoe> Shoes { get; set; } = [];

}
