using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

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
        return list.OrderBy(e => e.BrandName, SwedishOrder).ThenBy(e => e.Name, SwedishOrder).ToList();
    }

    public Task<EquipmentDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return ToDto(db.Equipment.Where(e => e.Id == id)).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<EquipmentDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return ToDto(db.Equipment.Where(e => e.Slug == slug)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EquipmentDto> CreateShoeAsync(ShoeInputDto input, CancellationToken cancellationToken = default)
    {
        var shoe = new Shoe { Name = input.Name, Slug = input.Slug };
        ApplyShared(shoe, input);
        ApplyShoe(shoe, input);
        db.Shoes.Add(shoe);
        await db.SaveChangesAsync(cancellationToken);
        return (await FindAsync(shoe.Id, cancellationToken))!;
    }

    public async Task<bool> UpdateShoeAsync(int id, ShoeInputDto input, CancellationToken cancellationToken = default)
    {
        // Only finds shoes, so updating other equipment through the shoe endpoint returns false
        var shoe = await db.Shoes.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (shoe is null)
        {
            return false;
        }

        ApplyShared(shoe, input);
        ApplyShoe(shoe, input);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Equipment.Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private static void ApplyShared(Equipment target, EquipmentInputDto input)
    {
        target.Name = input.Name;
        target.Slug = input.Slug;
        target.Price = input.Price;
        target.ImageUrl = input.ImageUrl;
        target.BrandId = input.BrandId!.Value;
        target.ShortDescriptionMarkdown = input.ShortDescriptionMarkdown;
        target.DescriptionMarkdown = input.DescriptionMarkdown;
    }

    private static void ApplyShoe(Shoe shoe, ShoeInputDto input)
    {
        shoe.Drop = input.Drop;
    }

    private static IQueryable<EquipmentDto> ToDto(IQueryable<Equipment> equipment)
    {
        return equipment.Select(e => new EquipmentDto
        {
            Id = e.Id,
            EquipmentType = EF.Property<EquipmentType>(e, "EquipmentType"),
            Name = e.Name,
            Slug = e.Slug,
            Price = e.Price,
            ImageUrl = e.ImageUrl,
            BrandId = e.BrandId,
            BrandName = e.Brand!.Name,
            ShortDescriptionMarkdown = e.ShortDescriptionMarkdown,
            DescriptionMarkdown = e.DescriptionMarkdown,
            Drop = e is Shoe ? ((Shoe)e).Drop : null
        });
    }
}
