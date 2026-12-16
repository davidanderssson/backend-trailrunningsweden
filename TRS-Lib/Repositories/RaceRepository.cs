using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class RaceRepository(TrsDbContext db) : IRaceRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<RaceDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var races = await db.Races.Select(r => new RaceDto { Id = r.Id, Name = LocalizedTextDto.From(r.Name)! }).ToListAsync(cancellationToken);
        return races.OrderBy(r => r.Name.Sv, SwedishOrder).ThenBy(r => r.Id).ToList();
    }

    public Task<RaceDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Races.Where(r => r.Id == id)
            .Select(r => new RaceDto { Id = r.Id, Name = LocalizedTextDto.From(r.Name)! })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RaceDto> CreateAsync(RaceInputDto input, CancellationToken cancellationToken = default)
    {
        var race = new Race { Name = input.Name.ToModel() };
        db.Races.Add(race);
        await db.SaveChangesAsync(cancellationToken);
        return new RaceDto { Id = race.Id, Name = LocalizedTextDto.From(race.Name)! };
    }

    public async Task<RaceDto?> UpdateAsync(int id, RaceInputDto input, CancellationToken cancellationToken = default)
    {
        var race = await db.Races.FindAsync([id], cancellationToken);
        if (race is null)
        {
            return null;
        }

        race.Name = input.Name.ToModel();
        await db.SaveChangesAsync(cancellationToken);
        return new RaceDto { Id = race.Id, Name = LocalizedTextDto.From(race.Name)! };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Races.Where(r => r.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> HasEditionsAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.RaceEditions.AnyAsync(e => e.RaceId == id, cancellationToken);
    }
}
