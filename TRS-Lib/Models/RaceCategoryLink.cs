namespace TRS_Lib.Models;

// The categories a race belongs to
public class RaceCategoryLink
{
    public int RaceId { get; set; }
    public Race? Race { get; set; }
    public int CategoryId { get; set; }
    public RaceCategory? Category { get; set; }
}
