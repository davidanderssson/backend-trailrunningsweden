namespace TRS_Lib.Models;

// A race that is held again and again, e.g. Höga Kusten Trail. Each time it's held is a RaceEdition.
public class Race
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    public List<RaceEdition> Editions { get; set; } = [];
}
