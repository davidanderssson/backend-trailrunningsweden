using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class RaceCategoryRepository(TrsDbContext db) : IRaceCategoryRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<RaceCategoryDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var categories = await db.RaceCategories.Select(c => new RaceCategoryDto { Id = c.Id, Name = LocalizedTextDto.From(c.Name)! }).ToListAsync(cancellationToken);
        return categories.OrderBy(c => c.Name.Sv, SwedishOrder).ToList();
    }

    public Task<RaceCategoryDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.RaceCategories.Where(c => c.Id == id)
            .Select(c => new RaceCategoryDto { Id = c.Id, Name = LocalizedTextDto.From(c.Name)! })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RaceCategoryDto> CreateAsync(RaceCategoryInputDto input, CancellationToken cancellationToken = default)
    {
        var category = new RaceCategory { Name = input.Name.ToModel() };
        db.RaceCategories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return new RaceCategoryDto { Id = category.Id, Name = LocalizedTextDto.From(category.Name)! };
    }

    public async Task<RaceCategoryDto?> UpdateAsync(int id, RaceCategoryInputDto input, CancellationToken cancellationToken = default)
    {
        var category = await db.RaceCategories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return null;
        }

        category.Name = input.Name.ToModel();
        await db.SaveChangesAsync(cancellationToken);
        return new RaceCategoryDto { Id = category.Id, Name = LocalizedTextDto.From(category.Name)! };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.RaceCategories.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.RaceCategoryLinks.AnyAsync(l => l.CategoryId == id, cancellationToken);
    }

    public async Task<List<int>> FindMissingAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var wanted = ids.Distinct().ToList();
        var existing = await db.RaceCategories.Where(c => wanted.Contains(c.Id)).Select(c => c.Id).ToListAsync(cancellationToken);
        return wanted.Except(existing).ToList();
    }
}
