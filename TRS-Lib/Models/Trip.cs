namespace TRS_Lib.Models;

public class Trip : Event
{
    // In SEK. Nullable because all event types share the Events table, and other types have no price.
    public decimal? Price { get; set; }
}
