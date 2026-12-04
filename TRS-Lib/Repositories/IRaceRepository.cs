using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface IRaceRepository
{
    // Sorted by name in Swedish order
    Task<List<RaceDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<RaceDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<RaceDto> CreateAsync(RaceInputDto input, CancellationToken cancellationToken = default);
    Task<RaceDto?> UpdateAsync(int id, RaceInputDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    // Whether the race has any editions
    Task<bool> HasEditionsAsync(int id, CancellationToken cancellationToken = default);
}
