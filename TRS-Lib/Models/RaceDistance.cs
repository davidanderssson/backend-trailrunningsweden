namespace TRS_Lib.Models;

public class RaceDistance
{
    public int Id { get; set; }
    public int RaceEditionId { get; set; }
    public RaceEdition? RaceEdition { get; set; }
    public required string Name { get; set; }
    public int DistanceMeters { get; set; }
    public int? ElevationGainMeters { get; set; }
    public int? Difficulty { get; set; }
    // Stored as jsonb. SurfaceId has no foreign key, so the API checks that the surfaces exist.
    public List<RaceSurface> Surfaces { get; set; } = [];
    // Stored as jsonb
    public RaceMap? Map { get; set; }

}
