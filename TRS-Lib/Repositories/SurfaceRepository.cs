using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class SurfaceRepository(TrsDbContext db) : ISurfaceRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<SurfaceDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var surfaces = await db.Surfaces.Select(s => new SurfaceDto { Id = s.Id, Name = LocalizedTextDto.From(s.Name)! }).ToListAsync(cancellationToken);
        return surfaces.OrderBy(s => s.Name.Sv, SwedishOrder).ToList();
    }

    public Task<SurfaceDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Surfaces.Where(s => s.Id == id)
            .Select(s => new SurfaceDto { Id = s.Id, Name = LocalizedTextDto.From(s.Name)! })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<SurfaceDto> CreateAsync(SurfaceInputDto input, CancellationToken cancellationToken = default)
    {
        var surface = new Surface { Name = input.Name.ToModel() };
        db.Surfaces.Add(surface);
        await db.SaveChangesAsync(cancellationToken);
        return new SurfaceDto { Id = surface.Id, Name = LocalizedTextDto.From(surface.Name)! };
    }

    public async Task<SurfaceDto?> UpdateAsync(int id, SurfaceInputDto input, CancellationToken cancellationToken = default)
    {
        var surface = await db.Surfaces.FindAsync([id], cancellationToken);
        if (surface is null)
        {
            return null;
        }

        surface.Name = input.Name.ToModel();
        await db.SaveChangesAsync(cancellationToken);
        return new SurfaceDto { Id = surface.Id, Name = LocalizedTextDto.From(surface.Name)! };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Surfaces.Where(s => s.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.RaceDistances.AnyAsync(d => d.Surfaces.Any(s => s.SurfaceId == id), cancellationToken)
            || await db.ShoeSurfaces.AnyAsync(l => l.SurfaceId == id, cancellationToken);
    }

    public async Task<List<int>> FindMissingAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var wanted = ids.Distinct().ToList();
        var existing = await db.Surfaces.Where(s => wanted.Contains(s.Id)).Select(s => s.Id).ToListAsync(cancellationToken);
        return wanted.Except(existing).ToList();
    }
}
