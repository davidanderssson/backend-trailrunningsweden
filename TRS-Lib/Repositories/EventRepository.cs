using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class EventRepository(TrsDbContext db) : IEventRepository
{
    public Task<List<EventDto>> ListAsync(EventFilter filter, CancellationToken cancellationToken = default)
    {
        var events = db.Events.AsQueryable();

        if (filter.OrganizationId is not null)
        {
            events = events.Where(e => e.OrganizationId == filter.OrganizationId);
        }
        if (filter.CountryId is not null)
        {
            events = events.Where(e => e.CountryId == filter.CountryId);
        }
        if (filter.ProvinceId is not null)
        {
            events = events.Where(e => e.ProvinceId == filter.ProvinceId);
        }
        if (filter.MunicipalityId is not null)
        {
            events = events.Where(e => e.MunicipalityId == filter.MunicipalityId);
        }
        if (filter.EventType is not null)
        {
            events = events.Where(e => EF.Property<EventType>(e, "EventType") == filter.EventType);
        }
        if (filter.From is not null)
        {
            // Multi-day events count for every period they overlap
            events = events.Where(e => (e.EndAt ?? e.StartAt) >= filter.From);
        }
        if (filter.To is not null)
        {
            events = events.Where(e => e.StartAt < filter.To);
        }

        return ToDto(events.OrderBy(e => e.StartAt).ThenBy(e => e.Name)).ToListAsync(cancellationToken);
    }

    public Task<EventDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        return ToDto(db.Events.Where(e => e.Id == id)).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<EventDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return ToDto(db.Events.Where(e => e.Slug == slug)).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<int?> FindOrganizationIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return db.Events.Where(e => e.Id == id).Select(e => (int?)e.OrganizationId).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EventLocation> ResolveLocationAsync(int? countryId, int? provinceId, int? municipalityId, CancellationToken cancellationToken = default)
    {
        if (municipalityId is not null)
        {
            var municipality = await db.Municipalities
                .Where(m => m.Id == municipalityId)
                .Select(m => new { m.ProvinceId, m.CountryId })
                .FirstOrDefaultAsync(cancellationToken);
            if (municipality is null)
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} does not exist.");
            }
            if (provinceId is not null && provinceId != municipality.ProvinceId)
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} is not in province {provinceId}.");
            }
            if (countryId is not null && countryId != municipality.CountryId)
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} is not in country {countryId}.");
            }
            return new EventLocation(municipality.CountryId, municipality.ProvinceId, municipalityId);
        }

        if (provinceId is not null)
        {
            var province = await db.Provinces
                .Where(p => p.Id == provinceId)
                .Select(p => new { p.CountryId })
                .FirstOrDefaultAsync(cancellationToken);
            if (province is null)
            {
                return new EventLocation(null, null, null, $"Province {provinceId} does not exist.");
            }
            if (countryId is not null && countryId != province.CountryId)
            {
                return new EventLocation(null, null, null, $"Province {provinceId} is not in country {countryId}.");
            }
            return new EventLocation(province.CountryId, provinceId, null);
        }

        if (countryId is not null && !await db.Countries.AnyAsync(c => c.Id == countryId, cancellationToken))
        {
            return new EventLocation(null, null, null, $"Country {countryId} does not exist.");
        }
        return new EventLocation(countryId, null, null);
    }

    public async Task<EventDto> CreateRaceAsync(RaceInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        var race = new Race { Name = input.Name, Slug = input.Slug };
        Apply(race, input, location);
        db.Races.Add(race);
        await db.SaveChangesAsync(cancellationToken);
        return (await FindAsync(race.Id, cancellationToken))!;
    }

    public async Task<bool> UpdateRaceAsync(int id, RaceInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        var race = await db.Races.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (race is null)
        {
            return false;
        }

        Apply(race, input, location);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Events.Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    private static void Apply(Race race, RaceInputDto input, EventLocation location)
    {
        race.OrganizationId = input.OrganizationId;
        race.Name = input.Name;
        race.Slug = input.Slug;
        // Postgres "timestamp with time zone" only accepts UTC values
        race.StartAt = input.StartAt!.Value.ToUniversalTime();
        race.EndAt = input.EndAt?.ToUniversalTime();
        race.CountryId = location.CountryId;
        race.ProvinceId = location.ProvinceId;
        race.MunicipalityId = location.MunicipalityId;
        race.Distances = input.Distances;
        race.InformationLink = input.InformationLink;
    }

    private static IQueryable<EventDto> ToDto(IQueryable<Event> events)
    {
        return events.Select(e => new EventDto
        {
            Id = e.Id,
            EventType = EF.Property<EventType>(e, "EventType"),
            Name = e.Name,
            Slug = e.Slug,
            StartAt = e.StartAt,
            EndAt = e.EndAt,
            OrganizationId = e.OrganizationId,
            OrganizationName = e.Organization!.Name,
            CountryId = e.CountryId,
            CountryName = e.Country != null ? e.Country.Name : null,
            ProvinceId = e.ProvinceId,
            ProvinceName = e.Province != null ? e.Province.Name : null,
            MunicipalityId = e.MunicipalityId,
            MunicipalityName = e.Municipality != null ? e.Municipality.Name : null,
            Distances = e is Race ? ((Race)e).Distances : null,
            InformationLink = e is Race ? ((Race)e).InformationLink : null
        });
    }
}
