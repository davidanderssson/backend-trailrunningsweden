namespace TRS_Lib.Models;

// The categories a race edition belongs to
public class RaceCategoryLink
{
    public int RaceEditionId { get; set; }
    public RaceEdition? RaceEdition { get; set; }
    public int CategoryId { get; set; }
    public RaceCategory? Category { get; set; }
}
