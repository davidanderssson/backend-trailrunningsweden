using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public interface IUploadedMediaRepository
{
    // Newest first. Page starts at 1. All organizations when organizationId is null.
    Task<UploadedMediaPageDto> ListAsync(int? organizationId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<UploadedMediaDto> CreateAsync(UploadedMedia media, CancellationToken cancellationToken = default);
}
