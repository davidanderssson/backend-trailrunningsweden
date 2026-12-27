namespace TRS_Lib.Models;

// A participant's progress on one element of a challenge. Calculated, not edited.
public class ChallengeParticipantElement
{
    public int ChallengeId { get; set; }
    public int ParticipantId { get; set; }
    public ChallengeParticipant? ChallengeParticipant { get; set; }
    public int ChallengeElementId { get; set; }
    public ChallengeElement? ChallengeElement { get; set; }
    // The number of race editions that hit the element
    public int Hits { get; set; }
    // Points challenges: the points from those results (before BestOf)
    public int Points { get; set; }
}
