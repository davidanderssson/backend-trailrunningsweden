namespace TRS_Lib.Services;

// How well a shoe fits a distance's surfaces, from 0 to 1.
//
// The fit is the weighted geometric mean of the shoe's suitability for each surface, weighted by the surface's share
// of the distance: fit = product of suitability ^ share. Shares are scaled to add up to 1, so a distance whose
// surfaces add up to less than 100% is judged on the surfaces given.
//
// Unlike a plain average, a poor match pulls the fit down much more than a good match lifts it:
// 80% trail at 0.95 and 20% asphalt at 0.05 gives 0.53 (an average would give 0.77), while 20% asphalt at 0.60
// gives 0.87. Suitability is floored at 0.01, so a surface the shoe is useless on lowers the fit a lot instead of
// making it 0 whatever its share: 1% at 0 next to 99% at 0.95 still gives 0.91.
// A surface the shoe has no rating for counts as 0.5 (unknown); RatedShare tells how much of the distance the
// shoe's ratings cover.
public static class ShoeSurfaceFit
{
    public const decimal UnratedSuitability = 0.5m;
    private const double MinSuitability = 0.01;

    public record Result(decimal Fit, decimal RatedShare);

    public static Result Calculate(IReadOnlyCollection<(int SurfaceId, decimal Share)> surfaces, IReadOnlyDictionary<int, decimal> suitabilities)
    {
        var total = surfaces.Sum(s => s.Share);
        if (total <= 0)
        {
            throw new ArgumentException("The surface shares must add up to more than 0.", nameof(surfaces));
        }

        double logFit = 0;
        decimal ratedShare = 0;
        foreach (var (surfaceId, share) in surfaces)
        {
            var weight = share / total;
            if (suitabilities.TryGetValue(surfaceId, out var suitability))
            {
                ratedShare += weight;
            }
            else
            {
                suitability = UnratedSuitability;
            }
            logFit += (double)weight * Math.Log(Math.Max((double)suitability, MinSuitability));
        }

        var fit = Math.Clamp(Math.Exp(logFit), 0, 1);
        return new Result(Math.Round((decimal)fit, 4), Math.Round(ratedShare, 4));
    }
}
