using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface ISurfaceRepository
{
    // Sorted by name in Swedish order
    Task<List<SurfaceDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<SurfaceDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<SurfaceDto> CreateAsync(SurfaceInputDto input, CancellationToken cancellationToken = default);
    Task<SurfaceDto?> UpdateAsync(int id, SurfaceInputDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    // Whether any race distance uses the surface or any shoe is rated for it
    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);
    // The ids among the given ones that don't exist
    Task<List<int>> FindMissingAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
