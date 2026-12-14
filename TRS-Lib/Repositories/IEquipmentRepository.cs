using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public interface IEquipmentRepository
{
    // Sorted by brand, then name, in Swedish order. Both filters are optional.
    Task<List<EquipmentDto>> ListAsync(int? brandId, EquipmentType? equipmentType, CancellationToken cancellationToken = default);
    Task<EquipmentDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<EquipmentDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<EquipmentDto> CreateShoeAsync(ShoeInputDto input, CancellationToken cancellationToken = default);
    // False if no shoe has the id
    Task<bool> UpdateShoeAsync(int id, ShoeInputDto input, CancellationToken cancellationToken = default);
    // The ids among these that no shoe has (other equipment types count as missing)
    Task<List<int>> FindMissingShoesAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
    // Shoes rated for at least one of the surfaces, with their computed fit (ShoeSurfaceFit), best fit first
    Task<List<ShoeSurfaceFitDto>> ListShoesBySurfaceFitAsync(
        IReadOnlyCollection<(int SurfaceId, decimal Share)> surfaces, decimal? minFit, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
