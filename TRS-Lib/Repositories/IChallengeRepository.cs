using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface IChallengeRepository
{
    // Sorted by Swedish name
    Task<List<ChallengeDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<ChallengeDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    // A slug in any language
    Task<ChallengeDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<ChallengeDto> CreateAsync(ChallengeInputDto input, CancellationToken cancellationToken = default);
    // False when the challenge doesn't exist. The caller has checked the references and the age category ids.
    Task<bool> UpdateAsync(int id, ChallengeInputDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    // Whether another challenge already uses any of the slugs, in any language
    Task<bool> SlugInUseAsync(LocalizedTextDto slug, int? exceptId, CancellationToken cancellationToken = default);
    // A message naming the first kind of referenced race, edition, distance or province that doesn't exist, or null
    Task<string?> FindMissingReferencesAsync(IReadOnlyCollection<ChallengeElementInputDto> elements, CancellationToken cancellationToken = default);
    Task<List<int>> FindAgeCategoryIdsAsync(int challengeId, CancellationToken cancellationToken = default);

    // Null when the challenge doesn't exist. The age category must be one of the challenge's (checked by the caller).
    Task<ChallengeLeaderboardDto?> GetLeaderboardAsync(int id, int? ageCategoryId, bool completedOnly, int skip, int take, CancellationToken cancellationToken = default);
    // Null when the participant has no standing in the challenge
    Task<ChallengeParticipantDto?> FindParticipantAsync(int id, int participantId, CancellationToken cancellationToken = default);

    // What challenges use, so it isn't deleted from under them
    Task<bool> UsesRaceAsync(int raceId, CancellationToken cancellationToken = default);
    Task<bool> UsesProvinceAsync(int provinceId, CancellationToken cancellationToken = default);
    // The edition itself or one of its distances
    Task<bool> UsesRaceEditionAsync(int raceEditionId, CancellationToken cancellationToken = default);
    // The ids, among these distances, of those that a challenge uses
    Task<List<int>> FindDistancesInChallengesAsync(IEnumerable<int> raceDistanceIds, CancellationToken cancellationToken = default);

    // Challenges whose standings are stale
    Task<List<int>> FindStaleAsync(CancellationToken cancellationToken = default);
    // Calculates the challenge's standings from the results and replaces the stored ones
    Task RecalculateAsync(int id, CancellationToken cancellationToken = default);
}
