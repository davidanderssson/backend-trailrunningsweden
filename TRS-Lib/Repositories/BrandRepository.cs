using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class BrandRepository(TrsDbContext db) : IBrandRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<BrandDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var brands = await db.Brands.Select(b => new BrandDto { Id = b.Id, Name = LocalizedTextDto.From(b.Name)!, Url = b.Url, LogoUrl = b.LogoUrl }).ToListAsync(cancellationToken);
        return brands.OrderBy(b => b.Name.Sv, SwedishOrder).ToList();
    }

    public Task<BrandDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Brands.Where(b => b.Id == id)
            .Select(b => new BrandDto { Id = b.Id, Name = LocalizedTextDto.From(b.Name)!, Url = b.Url, LogoUrl = b.LogoUrl })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<BrandDto> CreateAsync(BrandInputDto input, CancellationToken cancellationToken = default)
    {
        var brand = new Brand { Name = input.Name.ToModel(), Url = input.Url, LogoUrl = input.LogoUrl };
        db.Brands.Add(brand);
        await db.SaveChangesAsync(cancellationToken);
        return new BrandDto { Id = brand.Id, Name = LocalizedTextDto.From(brand.Name)!, Url = brand.Url, LogoUrl = brand.LogoUrl };
    }

    public async Task<BrandDto?> UpdateAsync(int id, BrandInputDto input, CancellationToken cancellationToken = default)
    {
        var brand = await db.Brands.FindAsync([id], cancellationToken);
        if (brand is null)
        {
            return null;
        }

        brand.Name = input.Name.ToModel();
        brand.Url = input.Url;
        brand.LogoUrl = input.LogoUrl;
        await db.SaveChangesAsync(cancellationToken);
        return new BrandDto { Id = brand.Id, Name = LocalizedTextDto.From(brand.Name)!, Url = brand.Url, LogoUrl = brand.LogoUrl };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Brands.Where(b => b.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Equipment.AnyAsync(e => e.BrandId == id, cancellationToken);
    }
}
