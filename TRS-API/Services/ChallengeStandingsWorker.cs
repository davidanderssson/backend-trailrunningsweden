using TRS_Lib.Repositories;

namespace TRS_API.Services;

// Calculates the standings of challenges that are stale (marked by result imports, race edition changes and challenge
// changes). Checks every few seconds; a failing challenge is logged and tried again on the next round.
public class ChallengeStandingsWorker(IServiceScopeFactory scopes, ILogger<ChallengeStandingsWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(3);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            try
            {
                await RecalculateStaleAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Couldn't look for stale challenge standings.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RecalculateStaleAsync(CancellationToken stoppingToken)
    {
        List<int> stale;
        using (var scope = scopes.CreateScope())
        {
            stale = await scope.ServiceProvider.GetRequiredService<IChallengeRepository>().FindStaleAsync(stoppingToken);
        }

        foreach (var id in stale)
        {
            // A scope (and DbContext) per challenge, so one failure doesn't affect the others
            using var scope = scopes.CreateScope();
            try
            {
                await scope.ServiceProvider.GetRequiredService<IChallengeRepository>().RecalculateAsync(id, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Couldn't calculate the standings of challenge {ChallengeId}.", id);
            }
        }
    }
}
