namespace TRS_Lib.Models;

// Points for a rank in a Points challenge, e.g. rank 1 gives 100 points
public class ChallengePointsScaleRow
{
    public int ChallengeId { get; set; }
    public Challenge? Challenge { get; set; }
    public int Rank { get; set; }
    public int Points { get; set; }
}
