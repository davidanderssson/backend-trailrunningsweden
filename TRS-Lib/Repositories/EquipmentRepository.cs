using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Services;

namespace TRS_Lib.Repositories;

public class EquipmentRepository(TrsDbContext db) : IEquipmentRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<EquipmentDto>> ListAsync(int? brandId, EquipmentType? equipmentType, CancellationToken cancellationToken = default)
    {
        var equipment = db.Equipment.AsQueryable();
        if (brandId is not null)
        {
            equipment = equipment.Where(e => e.BrandId == brandId);
        }
        if (equipmentType is not null)
        {
            equipment = equipment.Where(e => EF.Property<EquipmentType>(e, "EquipmentType") == equipmentType);
        }

        var list = await ToDto(equipment).ToListAsync(cancellationToken);
        await AddShoeSurfacesAsync(list, cancellationToken);
        return list.OrderBy(e => e.BrandName.Sv, SwedishOrder).ThenBy(e => e.Name.Sv, SwedishOrder).ToList();
    }

    public async Task<EquipmentDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await ToDto(db.Equipment.Where(e => e.Id == id)).FirstOrDefaultAsync(cancellationToken);
        await AddShoeSurfacesAsync(found, cancellationToken);
        return found;
    }

    public async Task<EquipmentDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var found = await ToDto(db.Equipment.Where(e => e.Slug == slug)).FirstOrDefaultAsync(cancellationToken);
        await AddShoeSurfacesAsync(found, cancellationToken);
        return found;
    }

    public async Task<EquipmentDto> CreateShoeAsync(ShoeInputDto input, CancellationToken cancellationToken = default)
    {
        var shoe = new Shoe { Name = input.Name.ToModel(), Slug = input.Slug };
        ApplyShared(shoe, input);
        ApplyShoe(shoe, input);
        db.Shoes.Add(shoe);
        await db.SaveChangesAsync(cancellationToken);
        return (await FindAsync(shoe.Id, cancellationToken))!;
    }

    public async Task<bool> UpdateShoeAsync(int id, ShoeInputDto input, CancellationToken cancellationToken = default)
    {
        // Only finds shoes, so updating other equipment through the shoe endpoint returns false
        var shoe = await db.Shoes.Include(s => s.Surfaces).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (shoe is null)
        {
            return false;
        }

        ApplyShared(shoe, input);
        ApplyShoe(shoe, input);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<int>> FindMissingShoesAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var wanted = ids.Distinct().ToList();
        var existing = await db.Shoes.Where(s => wanted.Contains(s.Id)).Select(s => s.Id).ToListAsync(cancellationToken);
        return wanted.Except(existing).ToList();
    }

    public async Task<List<ShoeSurfaceFitDto>> ListShoesBySurfaceFitAsync(
        IReadOnlyCollection<(int SurfaceId, decimal Share)> surfaces, decimal? minFit, CancellationToken cancellationToken = default)
    {
        var surfaceIds = surfaces.Select(s => s.SurfaceId).ToList();
        // Shoes without a rating for any of the surfaces would only get the unknown value, so they're left out
        var shoes = await db.Shoes
            .Where(s => s.Surfaces.Any(l => surfaceIds.Contains(l.SurfaceId)))
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Slug,
                BrandName = s.Brand!.Name,
                s.Price,
                s.ImageUrl,
                Ratings = s.Surfaces.Where(l => surfaceIds.Contains(l.SurfaceId)).Select(l => new { l.SurfaceId, l.Suitability }).ToList()
            })
            .ToListAsync(cancellationToken);

        return shoes
            .Select(s =>
            {
                var result = ShoeSurfaceFit.Calculate(surfaces, s.Ratings.ToDictionary(r => r.SurfaceId, r => r.Suitability));
                return new ShoeSurfaceFitDto
                {
                    ShoeId = s.Id,
                    Name = LocalizedTextDto.From(s.Name)!,
                    Slug = s.Slug,
                    BrandName = LocalizedTextDto.From(s.BrandName)!,
                    Price = s.Price,
                    ImageUrl = s.ImageUrl,
                    SurfaceFit = result.Fit,
                    RatedShare = result.RatedShare
                };
            })
            .Where(s => minFit is null || s.SurfaceFit >= minFit)
            .OrderByDescending(s => s.SurfaceFit)
            .ThenByDescending(s => s.RatedShare)
            .ThenBy(s => s.BrandName.Sv, SwedishOrder)
            .ThenBy(s => s.Name.Sv, SwedishOrder)
            .ToList();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Equipment.Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private static void ApplyShared(Equipment target, EquipmentInputDto input)
    {
        target.Name = input.Name.ToModel();
        target.Slug = input.Slug;
        target.Price = input.Price;
        target.ImageUrl = input.ImageUrl;
        target.BrandId = input.BrandId!.Value;
        target.ShortDescriptionMarkdown = input.ShortDescriptionMarkdown?.ToModel();
        target.DescriptionMarkdown = input.DescriptionMarkdown?.ToModel();
    }

    private static void ApplyShoe(Shoe shoe, ShoeInputDto input)
    {
        shoe.Drop = input.Drop;
        shoe.GeneralWidth = input.GeneralWidth;
        shoe.Cushioning = input.Cushioning;
        shoe.SoleFlexibility = input.SoleFlexibility;
        shoe.HeelCounterHardness = input.HeelCounterHardness;
        shoe.ToeBoxWidth = input.ToeBoxWidth;

        // Keeps the links that stay, so the same key isn't deleted and inserted again
        var wanted = input.Surfaces.ToDictionary(s => s.SurfaceId!.Value, s => s.Suitability!.Value);
        shoe.Surfaces.RemoveAll(l => !wanted.ContainsKey(l.SurfaceId));
        foreach (var link in shoe.Surfaces)
        {
            link.Suitability = wanted[link.SurfaceId];
        }
        shoe.Surfaces.AddRange(wanted
            .Where(w => !shoe.Surfaces.Any(l => l.SurfaceId == w.Key))
            .Select(w => new ShoeSurface { SurfaceId = w.Key, Suitability = w.Value }));
    }

    private Task AddShoeSurfacesAsync(EquipmentDto? found, CancellationToken cancellationToken)
    {
        return found is null ? Task.CompletedTask : AddShoeSurfacesAsync([found], cancellationToken);
    }

    // Loaded separately, as one query for the whole list
    private async Task AddShoeSurfacesAsync(List<EquipmentDto> list, CancellationToken cancellationToken)
    {
        var shoes = list.Where(e => e.EquipmentType == EquipmentType.Shoe).ToList();
        if (shoes.Count == 0)
        {
            return;
        }

        var shoeIds = shoes.Select(s => s.Id).ToList();
        var links = (await db.ShoeSurfaces
            .Where(l => shoeIds.Contains(l.ShoeId))
            .Select(l => new { l.ShoeId, Surface = new ShoeSurfaceDto { SurfaceId = l.SurfaceId, SurfaceName = LocalizedTextDto.From(l.Surface!.Name)!, Suitability = l.Suitability } })
            .ToListAsync(cancellationToken))
            .ToLookup(l => l.ShoeId, l => l.Surface);

        foreach (var shoe in shoes)
        {
            shoe.Surfaces = links[shoe.Id]
                .OrderByDescending(s => s.Suitability)
                .ThenBy(s => s.SurfaceName.Sv, SwedishOrder)
                .ToList();
        }
    }

    private static IQueryable<EquipmentDto> ToDto(IQueryable<Equipment> equipment)
    {
        return equipment.Select(e => new EquipmentDto
        {
            Id = e.Id,
            EquipmentType = EF.Property<EquipmentType>(e, "EquipmentType"),
            // Mapped after the query (EF allows that in the final Select)
            Name = LocalizedTextDto.From(e.Name)!,
            Slug = e.Slug,
            Price = e.Price,
            ImageUrl = e.ImageUrl,
            BrandId = e.BrandId,
            BrandName = LocalizedTextDto.From(e.Brand!.Name)!,
            ShortDescriptionMarkdown = LocalizedTextDto.From(e.ShortDescriptionMarkdown),
            DescriptionMarkdown = LocalizedTextDto.From(e.DescriptionMarkdown),
            Drop = e is Shoe ? ((Shoe)e).Drop : null,
            GeneralWidth = e is Shoe ? ((Shoe)e).GeneralWidth : null,
            Cushioning = e is Shoe ? ((Shoe)e).Cushioning : null,
            SoleFlexibility = e is Shoe ? ((Shoe)e).SoleFlexibility : null,
            HeelCounterHardness = e is Shoe ? ((Shoe)e).HeelCounterHardness : null,
            ToeBoxWidth = e is Shoe ? ((Shoe)e).ToeBoxWidth : null
        });
    }
}
