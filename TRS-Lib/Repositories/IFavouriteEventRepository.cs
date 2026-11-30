namespace TRS_Lib.Repositories;

public interface IFavouriteEventRepository
{
    // Does nothing if the event already is a favourite
    Task AddAsync(int userId, int eventId, CancellationToken cancellationToken = default);
    // False if the event wasn't a favourite
    Task<bool> RemoveAsync(int userId, int eventId, CancellationToken cancellationToken = default);
}
