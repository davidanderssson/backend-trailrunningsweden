namespace TRS_Lib.Models;

// How a challenge turns a participant's hits on its elements into a score
public enum ChallengeScoringMode
{
    // Complete every element; the score is the number of times the participant has done the element they've done least
    Rounds,
    // The score is the number of different elements the participant has done, e.g. provinces
    Collect,
    // Points from the challenge's points scale for the rank in each result
    Points
}
