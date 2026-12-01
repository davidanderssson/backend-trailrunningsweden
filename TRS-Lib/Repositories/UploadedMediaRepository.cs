using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class UploadedMediaRepository(TrsDbContext db) : IUploadedMediaRepository
{
    public async Task<UploadedMediaPageDto> ListAsync(int? organizationId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var media = db.UploadedMedia.AsQueryable();
        if (organizationId is not null)
        {
            media = media.Where(m => m.OrganizationId == organizationId);
        }

        var totalCount = await media.CountAsync(cancellationToken);
        // Id as tie-breaker, so media uploaded at the same moment don't move between pages
        var items = await media
            .OrderByDescending(m => m.UploadedAt).ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new UploadedMediaDto
            {
                Id = m.Id,
                OrganizationId = m.OrganizationId,
                UploadedByUserId = m.UploadedByUserId,
                UploadedAt = m.UploadedAt,
                MediaType = m.MediaType,
                MediaUrl = m.MediaUrl
            })
            .ToListAsync(cancellationToken);

        return new UploadedMediaPageDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (totalCount + pageSize - 1) / pageSize
        };
    }

    public async Task<UploadedMediaDto> CreateAsync(UploadedMedia media, CancellationToken cancellationToken = default)
    {
        // Postgres "timestamp with time zone" only accepts UTC values
        media.UploadedAt = media.UploadedAt.ToUniversalTime();
        db.UploadedMedia.Add(media);
        await db.SaveChangesAsync(cancellationToken);
        return new UploadedMediaDto
        {
            Id = media.Id,
            OrganizationId = media.OrganizationId,
            UploadedByUserId = media.UploadedByUserId,
            UploadedAt = media.UploadedAt,
            MediaType = media.MediaType,
            MediaUrl = media.MediaUrl
        };
    }
}
