using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class GeographyRepository(TrsDbContext db) : IGeographyRepository
{
    // The database's collation doesn't sort Å, Ä and Ö the Swedish way, so lists are sorted here
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<CountryDto>> ListCountriesAsync(bool includeHidden, CancellationToken cancellationToken = default)
    {
        var query = includeHidden ? db.Countries : db.Countries.Where(c => c.Display);
        var countries = await query.Select(c => new CountryDto { Id = c.Id, Name = LocalizedTextDto.From(c.Name)!, Display = c.Display }).ToListAsync(cancellationToken);
        return countries.OrderBy(c => c.Name.Sv, SwedishOrder).ToList();
    }

    public Task<CountryDto?> FindCountryAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Countries.Where(c => c.Id == id)
            .Select(c => new CountryDto { Id = c.Id, Name = LocalizedTextDto.From(c.Name)!, Display = c.Display })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CountryDto> CreateCountryAsync(CountryInputDto input, CancellationToken cancellationToken = default)
    {
        var country = new Country { Name = input.Name.ToModel(), Display = input.Display!.Value };
        db.Countries.Add(country);
        await db.SaveChangesAsync(cancellationToken);
        return new CountryDto { Id = country.Id, Name = LocalizedTextDto.From(country.Name)!, Display = country.Display };
    }

    public async Task<CountryDto?> UpdateCountryAsync(int id, CountryInputDto input, CancellationToken cancellationToken = default)
    {
        var country = await db.Countries.FindAsync([id], cancellationToken);
        if (country is null)
        {
            return null;
        }

        country.Name = input.Name.ToModel();
        country.Display = input.Display!.Value;
        await db.SaveChangesAsync(cancellationToken);
        return new CountryDto { Id = country.Id, Name = LocalizedTextDto.From(country.Name)!, Display = country.Display };
    }

    public async Task<bool> DeleteCountryAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Countries.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> CountryHasProvincesAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Provinces.AnyAsync(p => p.CountryId == id, cancellationToken);
    }

    public async Task<List<ProvinceDto>> ListProvincesAsync(int? countryId, CancellationToken cancellationToken = default)
    {
        var query = db.Provinces.AsQueryable();
        if (countryId is not null)
        {
            query = query.Where(p => p.CountryId == countryId);
        }

        var provinces = await query.Select(p => new ProvinceDto { Id = p.Id, CountryId = p.CountryId, Name = LocalizedTextDto.From(p.Name)! }).ToListAsync(cancellationToken);
        return provinces.OrderBy(p => p.Name.Sv, SwedishOrder).ToList();
    }

    public Task<ProvinceDto?> FindProvinceAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Provinces.Where(p => p.Id == id)
            .Select(p => new ProvinceDto { Id = p.Id, CountryId = p.CountryId, Name = LocalizedTextDto.From(p.Name)! })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ProvinceDto?> CreateProvinceAsync(ProvinceInputDto input, CancellationToken cancellationToken = default)
    {
        if (!await db.Countries.AnyAsync(c => c.Id == input.CountryId, cancellationToken))
        {
            return null;
        }

        var province = new Province { CountryId = input.CountryId, Name = input.Name.ToModel() };
        db.Provinces.Add(province);
        await db.SaveChangesAsync(cancellationToken);
        return new ProvinceDto { Id = province.Id, CountryId = province.CountryId, Name = LocalizedTextDto.From(province.Name)! };
    }

    public async Task<ProvinceDto?> UpdateProvinceAsync(int id, ProvinceInputDto input, CancellationToken cancellationToken = default)
    {
        var province = await db.Provinces.FindAsync([id], cancellationToken);
        if (province is null || !await db.Countries.AnyAsync(c => c.Id == input.CountryId, cancellationToken))
        {
            return null;
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (province.CountryId != input.CountryId)
        {
            // Municipalities store their country too, so keep them in step with the province
            await db.Municipalities
                .Where(m => m.ProvinceId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.CountryId, input.CountryId), cancellationToken);

            // A municipality only belongs to provinces in its own country: drop the links that now cross the border
            await db.MunicipalityProvinces
                .Where(l => (l.ProvinceId == id) != (l.Municipality!.ProvinceId == id))
                .ExecuteDeleteAsync(cancellationToken);
        }

        province.CountryId = input.CountryId;
        province.Name = input.Name.ToModel();
        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return new ProvinceDto { Id = province.Id, CountryId = province.CountryId, Name = LocalizedTextDto.From(province.Name)! };
    }

    public async Task<bool> DeleteProvinceAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Provinces.Where(p => p.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> ProvinceHasMunicipalitiesAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.MunicipalityProvinces.AnyAsync(l => l.ProvinceId == id, cancellationToken);
    }

    public async Task<List<MunicipalityDto>> ListMunicipalitiesAsync(int? countryId, int? provinceId, CancellationToken cancellationToken = default)
    {
        var query = db.Municipalities.AsQueryable();
        if (countryId is not null)
        {
            query = query.Where(m => m.CountryId == countryId);
        }
        if (provinceId is not null)
        {
            query = query.Where(m => m.ProvinceLinks.Any(l => l.ProvinceId == provinceId));
        }

        var municipalities = await ToMunicipalityDto(query).ToListAsync(cancellationToken);
        return municipalities.OrderBy(m => m.Name.Sv, SwedishOrder).ToList();
    }

    public Task<MunicipalityDto?> FindMunicipalityAsync(int id, CancellationToken cancellationToken = default)
    {
        return ToMunicipalityDto(db.Municipalities.Where(m => m.Id == id)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<MunicipalityDto?> CreateMunicipalityAsync(MunicipalityInputDto input, CancellationToken cancellationToken = default)
    {
        var countryId = await FindProvinceCountryIdAsync(input.ProvinceId, cancellationToken);
        if (countryId is null)
        {
            return null;
        }

        var municipality = new Municipality { ProvinceId = input.ProvinceId, CountryId = countryId.Value, Name = input.Name.ToModel() };
        municipality.ProvinceLinks.Add(new MunicipalityProvince { ProvinceId = input.ProvinceId });
        db.Municipalities.Add(municipality);
        await db.SaveChangesAsync(cancellationToken);
        return await FindMunicipalityAsync(municipality.Id, cancellationToken);
    }

    public async Task<MunicipalityDto?> UpdateMunicipalityAsync(int id, MunicipalityInputDto input, CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.Include(m => m.ProvinceLinks).FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        var countryId = await FindProvinceCountryIdAsync(input.ProvinceId, cancellationToken);
        if (municipality is null || countryId is null)
        {
            return null;
        }

        if (municipality.ProvinceId != input.ProvinceId)
        {
            // The new main province replaces the old one. If the country changes, the other provinces no longer fit.
            municipality.ProvinceLinks.RemoveAll(l => l.ProvinceId == municipality.ProvinceId || countryId != municipality.CountryId);
            if (!municipality.ProvinceLinks.Any(l => l.ProvinceId == input.ProvinceId))
            {
                municipality.ProvinceLinks.Add(new MunicipalityProvince { ProvinceId = input.ProvinceId });
            }
        }

        municipality.ProvinceId = input.ProvinceId;
        municipality.CountryId = countryId.Value;
        municipality.Name = input.Name.ToModel();
        await db.SaveChangesAsync(cancellationToken);
        return await FindMunicipalityAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteMunicipalityAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Municipalities.Where(m => m.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public async Task AddMunicipalityToProvinceAsync(int municipalityId, int provinceId, CancellationToken cancellationToken = default)
    {
        if (!await db.MunicipalityProvinces.AnyAsync(l => l.MunicipalityId == municipalityId && l.ProvinceId == provinceId, cancellationToken))
        {
            db.MunicipalityProvinces.Add(new MunicipalityProvince { MunicipalityId = municipalityId, ProvinceId = provinceId });
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> RemoveMunicipalityFromProvinceAsync(int municipalityId, int provinceId, CancellationToken cancellationToken = default)
    {
        return await db.MunicipalityProvinces
            .Where(l => l.MunicipalityId == municipalityId && l.ProvinceId == provinceId)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private static IQueryable<MunicipalityDto> ToMunicipalityDto(IQueryable<Municipality> municipalities)
    {
        return municipalities.Select(m => new MunicipalityDto
        {
            Id = m.Id,
            ProvinceId = m.ProvinceId,
            ProvinceIds = m.ProvinceLinks.OrderBy(l => l.ProvinceId).Select(l => l.ProvinceId).ToList(),
            CountryId = m.CountryId,
            Name = LocalizedTextDto.From(m.Name)!
        });
    }

    private async Task<int?> FindProvinceCountryIdAsync(int provinceId, CancellationToken cancellationToken)
    {
        return await db.Provinces.Where(p => p.Id == provinceId).Select(p => (int?)p.CountryId).FirstOrDefaultAsync(cancellationToken);
    }
}
