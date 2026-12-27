namespace TRS_Lib.Models;

// One runner's result on a distance of a race edition. Imported as a whole list per edition.
public class RaceResult
{
    public int Id { get; set; }
    public int RaceEditionId { get; set; }
    public RaceEdition? RaceEdition { get; set; }
    // Always one of the edition's distances
    public int RaceDistanceId { get; set; }
    public RaceDistance? RaceDistance { get; set; }
    // Matched or created on import from the normalized names and the birthdate
    public int ParticipantId { get; set; }
    public Participant? Participant { get; set; }
    // Placing on the distance and within the gender, from 1. Ties share a placing.
    public int OverallRanking { get; set; }
    public int GenderRanking { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    // NameNormalizer.Normalize of the names, used to find the participant
    public required string NormalizedFirstName { get; set; }
    public required string NormalizedLastName { get; set; }
    public Gender Gender { get; set; }
    public DateOnly Birthdate { get; set; }
    // ISO 3166-1 alpha-3 country code, e.g. "SWE"
    public required string Nationality { get; set; }
    // Text, since some races use bibs like "A12"
    public string? BibNumber { get; set; }
    public string? City { get; set; }
    public string? Team { get; set; }
    public string? Club { get; set; }
}
