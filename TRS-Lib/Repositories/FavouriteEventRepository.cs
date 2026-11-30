using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Models;

namespace TRS_Lib.Repositories;

public class FavouriteEventRepository(TrsDbContext db) : IFavouriteEventRepository
{
    public async Task AddAsync(int userId, int eventId, CancellationToken cancellationToken = default)
    {
        // ON CONFLICT so that two requests at the same time don't fail on the primary key
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "FavouriteEvents" ("UserId", "EventId", "CreatedAt")
            VALUES ({userId}, {eventId}, {DateTimeOffset.UtcNow})
            ON CONFLICT DO NOTHING
            """, cancellationToken);
    }

    public async Task<bool> RemoveAsync(int userId, int eventId, CancellationToken cancellationToken = default)
    {
        return await db.FavouriteEvents
            .Where(f => f.UserId == userId && f.EventId == eventId)
            .ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
