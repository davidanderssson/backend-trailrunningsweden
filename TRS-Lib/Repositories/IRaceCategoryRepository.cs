using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface IRaceCategoryRepository
{
    // Sorted by name in Swedish order
    Task<List<RaceCategoryDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<RaceCategoryDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<RaceCategoryDto> CreateAsync(RaceCategoryInputDto input, CancellationToken cancellationToken = default);
    Task<RaceCategoryDto?> UpdateAsync(int id, RaceCategoryInputDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    // Whether any race has the category
    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);
    // The ids that don't exist
    Task<List<int>> FindMissingAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
