using TRS_Lib.Dtos;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

// All filters are optional. From/To select events that overlap the period [From, To).
public record EventFilter(
    int? OrganizationId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    int? CountryId = null,
    int? ProvinceId = null,
    int? MunicipalityId = null,
    EventType? EventType = null,
    int? RaceId = null);

// A checked location: the levels above the most specific one are filled in, or Error says what is wrong
public record EventLocation(int? CountryId, int? ProvinceId, int? MunicipalityId, string? Error = null);

public interface IEventRepository
{
    Task<List<EventDto>> ListAsync(EventFilter filter, CancellationToken cancellationToken = default);
    // The user's favourite events, sorted by start time
    Task<List<EventDto>> ListFavouritesAsync(int userId, CancellationToken cancellationToken = default);
    Task<EventDto?> FindAsync(int id, CancellationToken cancellationToken = default);
    Task<EventDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
    // The event's organization id, or null if there is no such event
    Task<int?> FindOrganizationIdAsync(int id, CancellationToken cancellationToken = default);

    Task<EventLocation> ResolveLocationAsync(int? countryId, int? provinceId, int? municipalityId, CancellationToken cancellationToken = default);

    Task<bool> SlugInUseAsync(LocalizedTextDto slug, int? exceptId, CancellationToken cancellationToken = default);

    Task<EventDto> CreateRaceEditionAsync(RaceEditionInputDto input, EventLocation location, CancellationToken cancellationToken = default);
    // Returns false if there is no race edition with that id
    Task<bool> UpdateRaceEditionAsync(int id, RaceEditionInputDto input, EventLocation location, CancellationToken cancellationToken = default);

    // The ids of the race edition's distances
    Task<List<int>> FindDistanceIdsAsync(int raceEditionId, CancellationToken cancellationToken = default);

    Task<EventDto> CreateTripAsync(TripInputDto input, EventLocation location, CancellationToken cancellationToken = default);
    // Returns false if there is no trip with that id
    Task<bool> UpdateTripAsync(int id, TripInputDto input, EventLocation location, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
