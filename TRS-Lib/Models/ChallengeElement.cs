namespace TRS_Lib.Models;

// Something a result can count for in a challenge: exactly one of a race, a race edition, a distance or a province
// (the province set on the race edition). A participant hits an element at most once per race edition.
public class ChallengeElement
{
    public int Id { get; set; }
    public int ChallengeId { get; set; }
    public Challenge? Challenge { get; set; }
    public int? RaceId { get; set; }
    public Race? Race { get; set; }
    public int? RaceEditionId { get; set; }
    public RaceEdition? RaceEdition { get; set; }
    public int? RaceDistanceId { get; set; }
    public RaceDistance? RaceDistance { get; set; }
    public int? ProvinceId { get; set; }
    public Province? Province { get; set; }
}
