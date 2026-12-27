using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface IRaceResultRepository
{
    // Sorted by the distances' order, then by overall ranking. Optionally only one distance.
    Task<List<RaceResultDto>> ListAsync(int raceEditionId, int? raceDistanceId, CancellationToken cancellationToken = default);
    // Replaces all of the distance's results with these. The caller has checked that the distance belongs to the edition.
    Task ReplaceAsync(int raceEditionId, int raceDistanceId, IReadOnlyCollection<RaceResultInputDto> results, CancellationToken cancellationToken = default);
    // The ids, among the given distances, of those that have results
    Task<List<int>> FindDistancesWithResultsAsync(IEnumerable<int> raceDistanceIds, CancellationToken cancellationToken = default);
}
