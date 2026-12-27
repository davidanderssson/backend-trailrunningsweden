namespace TRS_Lib.Models;

// A runner, across all race results. Unique on the normalized names and the birthdate: importing a result finds the
// participant with the same NormalizedFirstName, NormalizedLastName and Birthdate, or creates one.
public class Participant
{
    public int Id { get; set; }
    // As written in the first result that created the participant
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    // NameNormalizer.Normalize of the names, e.g. "Tigér" -> "tiger"
    public required string NormalizedFirstName { get; set; }
    public required string NormalizedLastName { get; set; }
    public DateOnly Birthdate { get; set; }
    // From the results: set by the first, and updated by later imports unless they say Unknown
    public Gender Gender { get; set; }
    public List<RaceResult> Results { get; set; } = [];
}
