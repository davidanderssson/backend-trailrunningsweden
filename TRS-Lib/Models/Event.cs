namespace TRS_Lib.Models;

// Base class for all event types. Every type is stored in the same Events table,
// with an EventType column telling which type each row is (table-per-hierarchy).
public abstract class Event
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    // For use in URLs, per language. No two events share a slug in any language. Set by the client, not generated.
    public required LocalizedText Slug { get; set; }
    public EventStatus Status { get; set; }
    public DateTimeOffset StartAt { get; set; }
    // Set for events that last more than one day
    public DateTimeOffset? EndAt { get; set; }
    public int OrganizationId { get; set; }
    public Organization? Organization { get; set; }

    // Where the event takes place, all optional. When a municipality or province is set,
    // the levels above it are filled in from it, so filtering by country or province finds the event.
    public int? CountryId { get; set; }
    public Country? Country { get; set; }
    public int? ProvinceId { get; set; }
    public Province? Province { get; set; }
    public int? MunicipalityId { get; set; }
    public Municipality? Municipality { get; set; }
    // Free text describing where it takes place, e.g. "Start vid Bollstabruks kyrka"
    public LocalizedText? Location { get; set; }
}
