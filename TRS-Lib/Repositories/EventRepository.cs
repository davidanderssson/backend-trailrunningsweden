using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class EventRepository(TrsDbContext db) : IEventRepository
{
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);

    public async Task<List<EventDto>> ListAsync(EventFilter filter, CancellationToken cancellationToken = default)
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
            // Also events in a municipality that belongs to the province without it being the event's province,
            // e.g. a race in Nacka (Södermanland) is found under Stockholm too
            events = events.Where(e => e.ProvinceId == filter.ProvinceId
                || (e.Municipality != null && e.Municipality.ProvinceLinks.Any(l => l.ProvinceId == filter.ProvinceId)));
        }
        if (filter.MunicipalityId is not null)
        {
            events = events.Where(e => e.MunicipalityId == filter.MunicipalityId);
        }
        if (filter.RaceId is not null)
        {
            events = events.Where(e => e is RaceEdition && ((RaceEdition)e).RaceId == filter.RaceId);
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

        var list = await ToDto(events.OrderBy(e => e.StartAt).ThenBy(e => e.Name.Sv)).ToListAsync(cancellationToken);
        await AddRaceDetailsAsync(list, cancellationToken);
        return list;
    }

    public async Task<List<EventDto>> ListFavouritesAsync(int userId, CancellationToken cancellationToken = default)
    {
        var favourites = db.Events.Where(e => db.FavouriteEvents.Any(f => f.UserId == userId && f.EventId == e.Id));
        var list = await ToDto(favourites.OrderBy(e => e.StartAt).ThenBy(e => e.Name.Sv)).ToListAsync(cancellationToken);
        await AddRaceDetailsAsync(list, cancellationToken);
        return list;
    }

    public async Task<EventDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await ToDto(db.Events.Where(e => e.Id == id)).FirstOrDefaultAsync(cancellationToken);
        await AddRaceDetailsAsync(found, cancellationToken);
        return found;
    }

    public async Task<EventDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        // A slug in any language finds the event; no two events share a slug (see SlugInUseAsync)
        var found = await ToDto(db.Events.Where(e => e.Slug.Sv == slug || e.Slug.En == slug || e.Slug.Da == slug || e.Slug.No == slug || e.Slug.Fi == slug))
            .FirstOrDefaultAsync(cancellationToken);
        await AddRaceDetailsAsync(found, cancellationToken);
        return found;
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
                .Select(m => new { m.ProvinceId, m.CountryId, ProvinceIds = m.ProvinceLinks.Select(l => l.ProvinceId).ToList() })
                .FirstOrDefaultAsync(cancellationToken);
            if (municipality is null)
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} does not exist.");
            }
            // Any of the municipality's provinces may be given; without one the main province is used
            if (provinceId is not null && !municipality.ProvinceIds.Contains(provinceId.Value))
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} is not in province {provinceId}.");
            }
            if (countryId is not null && countryId != municipality.CountryId)
            {
                return new EventLocation(null, null, null, $"Municipality {municipalityId} is not in country {countryId}.");
            }
            return new EventLocation(municipality.CountryId, provinceId ?? municipality.ProvinceId, municipalityId);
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

    // Whether another event already uses any of the slugs, in any language. The database's unique indexes only
    // catch the same slug in the same language.
    public Task<bool> SlugInUseAsync(LocalizedTextDto slug, int? exceptId, CancellationToken cancellationToken = default)
    {
        var slugs = slug.ToModel() is var s ? new[] { s.Sv, s.En, s.Da, s.No, s.Fi }.OfType<string>().Distinct().ToList() : [];
        return db.Events.AnyAsync(e => e.Id != exceptId && (
            slugs.Contains(e.Slug.Sv) || slugs.Contains(e.Slug.En!) || slugs.Contains(e.Slug.Da!) ||
            slugs.Contains(e.Slug.No!) || slugs.Contains(e.Slug.Fi!)), cancellationToken);
    }

    public Task<EventDto> CreateRaceEditionAsync(RaceEditionInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        return CreateAsync(new RaceEdition { Name = input.Name.ToModel(), Slug = input.Slug.ToModel() }, input, location, ApplyRaceEdition, cancellationToken);
    }

    public async Task<bool> UpdateRaceEditionAsync(int id, RaceEditionInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        var updated = await UpdateAsync(db.RaceEditions.Include(r => r.Distances).ThenInclude(d => d.Shoes).Include(r => r.CategoryLinks), id, input, location, ApplyRaceEdition, cancellationToken);
        if (updated)
        {
            // Its race, province, date or status may have changed, which challenges count by
            await db.MarkChallengeStandingsStaleAsync(cancellationToken);
        }
        return updated;
    }

    public Task<EventDto> CreateTripAsync(TripInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        return CreateAsync(new Trip { Name = input.Name.ToModel(), Slug = input.Slug.ToModel() }, input, location, ApplyTrip, cancellationToken);
    }

    public Task<bool> UpdateTripAsync(int id, TripInputDto input, EventLocation location, CancellationToken cancellationToken = default)
    {
        return UpdateAsync(db.Trips, id, input, location, ApplyTrip, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await db.Events.Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken) == 0)
        {
            return false;
        }
        // A race edition's results are deleted with it
        await db.MarkChallengeStandingsStaleAsync(cancellationToken);
        return true;
    }

    private async Task<EventDto> CreateAsync<TEvent, TInput>(
        TEvent newEvent, TInput input, EventLocation location, Action<TEvent, TInput> applyOwnFields, CancellationToken cancellationToken)
        where TEvent : Event
        where TInput : EventInputDto
    {
        ApplyShared(newEvent, input, location);
        applyOwnFields(newEvent, input);
        db.Set<TEvent>().Add(newEvent);
        await db.SaveChangesAsync(cancellationToken);
        return (await FindAsync(newEvent.Id, cancellationToken))!;
    }

    // Only finds events of type TEvent, so updating a race edition through the trip endpoint returns false.
    // The query must include whatever applyOwnFields replaces, e.g. a race edition's distances.
    private async Task<bool> UpdateAsync<TEvent, TInput>(
        IQueryable<TEvent> events, int id, TInput input, EventLocation location, Action<TEvent, TInput> applyOwnFields, CancellationToken cancellationToken)
        where TEvent : Event
        where TInput : EventInputDto
    {
        var existing = await events.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        ApplyShared(existing, input, location);
        applyOwnFields(existing, input);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void ApplyShared(Event target, EventInputDto input, EventLocation location)
    {
        target.OrganizationId = input.OrganizationId;
        target.Name = input.Name.ToModel();
        target.Slug = input.Slug.ToModel();
        target.Status = input.Status!.Value;
        // Postgres "timestamp with time zone" only accepts UTC values
        target.StartAt = input.StartAt!.Value.ToUniversalTime();
        target.EndAt = input.EndAt?.ToUniversalTime();
        target.CountryId = location.CountryId;
        target.ProvinceId = location.ProvinceId;
        target.MunicipalityId = location.MunicipalityId;
        target.Location = input.Location?.ToModel();
    }

    private static void ApplyRaceEdition(RaceEdition race, RaceEditionInputDto input)
    {
        race.RaceId = input.RaceId!.Value;
        // Distances with the id of a current distance are updated, so their shoe links stay. The rest are new, and
        // current distances that aren't listed are deleted when saving. The controller has checked the ids.
        var keptIds = input.Distances.Where(d => d.Id > 0).Select(d => d.Id!.Value).ToHashSet();
        race.Distances.RemoveAll(d => !keptIds.Contains(d.Id));
        for (var position = 0; position < input.Distances.Count; position++)
        {
            var d = input.Distances[position];
            var distance = d.Id > 0 ? race.Distances.First(x => x.Id == d.Id) : null;
            if (distance is null)
            {
                distance = new RaceDistance { Name = d.Name.ToModel() };
                race.Distances.Add(distance);
            }
            distance.Position = position;
            distance.Name = d.Name.ToModel();
            distance.DistanceMeters = d.DistanceMeters!.Value;
            distance.ElevationGainMeters = d.ElevationGainMeters;
            distance.Difficulty = d.Difficulty;
            distance.Surfaces = d.Surfaces.Select(s => new RaceDistanceSurface { SurfaceId = s.SurfaceId!.Value, Percentage = s.Percentage!.Value }).ToList();
            distance.Map = d.Map is null ? null : new RaceDistanceMap { EmbedUrl = d.Map.EmbedUrl };
            ApplyDistanceShoes(distance, d);
        }
        // Keeps the links that stay, so the same key isn't deleted and inserted again
        var categoryIds = input.CategoryIds.Distinct().ToList();
        race.CategoryLinks.RemoveAll(l => !categoryIds.Contains(l.CategoryId));
        race.CategoryLinks.AddRange(categoryIds
            .Where(id => !race.CategoryLinks.Any(l => l.CategoryId == id))
            .Select(id => new RaceCategoryLink { CategoryId = id }));
        race.InformationUrl = input.InformationUrl;
        race.RegistrationUrl = input.RegistrationUrl;
        race.DescriptionMarkdown = input.DescriptionMarkdown?.ToModel();
    }

    // Keeps the links that stay, so the same key isn't deleted and inserted again
    private static void ApplyDistanceShoes(RaceDistance distance, RaceDistanceInputDto input)
    {
        var wanted = input.Shoes.ToDictionary(s => s.ShoeId!.Value, s => s.SurfaceFit!.Value);
        distance.Shoes.RemoveAll(l => !wanted.ContainsKey(l.ShoeId));
        foreach (var link in distance.Shoes)
        {
            link.SurfaceFit = wanted[link.ShoeId];
        }
        distance.Shoes.AddRange(wanted
            .Where(w => !distance.Shoes.Any(l => l.ShoeId == w.Key))
            .Select(w => new RaceDistanceShoe { ShoeId = w.Key, SurfaceFit = w.Value }));
    }

    public Task<List<int>> FindDistanceIdsAsync(int raceEditionId, CancellationToken cancellationToken = default)
    {
        return db.RaceDistances.Where(d => d.RaceEditionId == raceEditionId).Select(d => d.Id).ToListAsync(cancellationToken);
    }

    private static void ApplyTrip(Trip trip, TripInputDto input)
    {
        trip.Price = input.Price;
    }

    private Task AddRaceDetailsAsync(EventDto? found, CancellationToken cancellationToken)
    {
        return found is null ? Task.CompletedTask : AddRaceDetailsAsync([found], cancellationToken);
    }

    // Distances, their shoes and categories are loaded separately: the surfaces are jsonb and their names come from the Surfaces table
    private async Task AddRaceDetailsAsync(List<EventDto> list, CancellationToken cancellationToken)
    {
        var races = list.Where(e => e.EventType == EventType.RaceEdition).ToList();
        if (races.Count == 0)
        {
            return;
        }

        var raceIds = races.Select(r => r.Id).ToList();
        var distances = await db.RaceDistances.AsNoTracking()
            .Where(d => raceIds.Contains(d.RaceEditionId))
            .OrderBy(d => d.Position).ThenBy(d => d.Id)
            .ToListAsync(cancellationToken);
        var distanceIds = distances.Select(d => d.Id).ToList();
        var shoes = (await db.RaceDistanceShoes
            .Where(l => distanceIds.Contains(l.RaceDistanceId))
            .Select(l => new
            {
                l.RaceDistanceId,
                Shoe = new RaceDistanceShoeDto
                {
                    ShoeId = l.ShoeId,
                    Name = LocalizedTextDto.From(l.Shoe!.Name)!,
                    Slug = l.Shoe.Slug,
                    BrandName = LocalizedTextDto.From(l.Shoe.Brand!.Name)!,
                    ImageUrl = l.Shoe.ImageUrl,
                    SurfaceFit = l.SurfaceFit
                }
            })
            .ToListAsync(cancellationToken))
            .ToLookup(l => l.RaceDistanceId, l => l.Shoe);
        var surfaceNames = await db.Surfaces.ToDictionaryAsync(s => s.Id, s => LocalizedTextDto.From(s.Name)!, cancellationToken);
        var byRace = distances.ToLookup(d => d.RaceEditionId);
        var categories = (await db.RaceCategoryLinks
            .Where(l => raceIds.Contains(l.RaceEditionId))
            .Select(l => new { l.RaceEditionId, Category = new RaceCategoryDto { Id = l.CategoryId, Name = LocalizedTextDto.From(l.Category!.Name)! } })
            .ToListAsync(cancellationToken))
            .ToLookup(l => l.RaceEditionId, l => l.Category);

        foreach (var race in races)
        {
            race.Categories = categories[race.Id].OrderBy(c => c.Name.Sv, SwedishOrder).ToList();
            race.Distances = byRace[race.Id].Select(d => new RaceDistanceDto
            {
                Id = d.Id,
                Name = LocalizedTextDto.From(d.Name)!,
                DistanceMeters = d.DistanceMeters,
                ElevationGainMeters = d.ElevationGainMeters,
                Difficulty = d.Difficulty,
                Surfaces = d.Surfaces.Select(s => new RaceDistanceSurfaceDto
                {
                    SurfaceId = s.SurfaceId,
                    // A surface can't be deleted while in use, so a missing name shouldn't happen
                    SurfaceName = surfaceNames.GetValueOrDefault(s.SurfaceId) ?? new LocalizedTextDto { Sv = "" },
                    Percentage = s.Percentage
                }).ToList(),
                Map = d.Map is null ? null : new RaceDistanceMapDto { EmbedUrl = d.Map.EmbedUrl },
                Shoes = shoes[d.Id]
                    .OrderByDescending(s => s.SurfaceFit)
                    .ThenBy(s => s.BrandName.Sv, SwedishOrder)
                    .ThenBy(s => s.Name.Sv, SwedishOrder)
                    .ToList()
            }).ToList();
        }
    }

    private static IQueryable<EventDto> ToDto(IQueryable<Event> events)
    {
        return events.Select(e => new EventDto
        {
            Id = e.Id,
            EventType = EF.Property<EventType>(e, "EventType"),
            // The texts per language are mapped after the query (EF allows that in the final Select)
            Name = LocalizedTextDto.From(e.Name)!,
            Slug = LocalizedTextDto.From(e.Slug)!,
            Status = e.Status,
            StartAt = e.StartAt,
            EndAt = e.EndAt,
            OrganizationId = e.OrganizationId,
            OrganizationName = e.Organization!.Name,
            CountryId = e.CountryId,
            CountryName = LocalizedTextDto.From(e.Country != null ? e.Country.Name : null),
            ProvinceId = e.ProvinceId,
            ProvinceName = LocalizedTextDto.From(e.Province != null ? e.Province.Name : null),
            MunicipalityId = e.MunicipalityId,
            MunicipalityName = LocalizedTextDto.From(e.Municipality != null ? e.Municipality.Name : null),
            Location = LocalizedTextDto.From(e.Location),
            RaceId = e is RaceEdition ? ((RaceEdition)e).RaceId : null,
            RaceName = LocalizedTextDto.From(e is RaceEdition ? ((RaceEdition)e).Race!.Name : null),
            InformationUrl = e is RaceEdition ? ((RaceEdition)e).InformationUrl : null,
            RegistrationUrl = e is RaceEdition ? ((RaceEdition)e).RegistrationUrl : null,
            DescriptionMarkdown = LocalizedTextDto.From(e is RaceEdition ? ((RaceEdition)e).DescriptionMarkdown : null),
            Price = e is Trip ? ((Trip)e).Price : null
        });
    }
}
