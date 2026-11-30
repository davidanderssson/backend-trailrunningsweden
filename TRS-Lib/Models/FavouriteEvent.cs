namespace TRS_Lib.Models;

// A user's favourite event (any event type). The key is UserId + EventId, so an event is a favourite at most once per user.
public class FavouriteEvent
{
    public int UserId { get; set; }
    public User? User { get; set; }
    public int EventId { get; set; }
    public Event? Event { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
