using TRS_Lib.Dtos;

namespace TRS_Lib.Repositories;

public interface IBrandRepository
{
    // Sorted by name in Swedish order
    Task<List<BrandDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<BrandDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<BrandDto> CreateAsync(BrandInputDto input, CancellationToken cancellationToken = default);
    Task<BrandDto?> UpdateAsync(int id, BrandInputDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    // Whether any equipment has the brand
    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);
}
