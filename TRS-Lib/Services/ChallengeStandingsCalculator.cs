using TRS_Lib.Models;

namespace TRS_Lib.Services;

// Calculates a challenge's standings from the results that can count for it. Pure logic: ChallengeRepository loads the
// rules and results and stores what this returns.
public static class ChallengeStandingsCalculator
{
    public record Rules(
        ChallengeScoringMode ScoringMode,
        ChallengeRankBasis? RankBasis,
        int? BestOf,
        int? ParticipationPoints,
        int? CompletionTarget,
        int? Season,
        IReadOnlyList<ElementRule> Elements,
        IReadOnlyDictionary<int, int> PointsByRank,
        IReadOnlyList<AgeCategoryRule> AgeCategories);

    public record ElementRule(int Id, int? RaceId, int? RaceEditionId, int? RaceDistanceId, int? ProvinceId);

    public record AgeCategoryRule(int Id, Gender? Gender, int? MinAge, int? MaxAge);

    // One result, with what's needed to match it to elements and categories. The date is the edition's Swedish date.
    public record ResultRow(
        int ParticipantId, int RaceEditionId, int RaceDistanceId, int RaceId, int? ProvinceId, DateOnly Date,
        int OverallRanking, int GenderRanking, Gender Gender, DateOnly Birthdate);

    public record Standing(
        int ParticipantId, int Score, int OverallRanking, bool Completed, DateOnly? CompletedAt, int ResultCount,
        IReadOnlyList<ElementProgress> Elements, IReadOnlyList<CategoryRanking> AgeCategories);

    public record ElementProgress(int ElementId, int Hits, int Points);

    public record CategoryRanking(int AgeCategoryId, int Score, int Ranking);

    // A result counting for an element. One per participant, element and race edition.
    private record Hit(int ElementId, int RaceEditionId, DateOnly Date, ResultRow Result);

    public static List<Standing> Calculate(Rules rules, IReadOnlyCollection<ResultRow> results)
    {
        // A participant can have several results in one edition (e.g. two distances); the best placed one counts
        var hitsByParticipant = results
            .SelectMany(result => rules.Elements.Where(e => Matches(e, result)).Select(e => new Hit(e.Id, result.RaceEditionId, result.Date, result)))
            .GroupBy(h => (h.Result.ParticipantId, h.ElementId, h.RaceEditionId))
            .Select(g => g.OrderBy(h => h.Result.OverallRanking).First())
            .GroupBy(h => h.Result.ParticipantId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Ranks within an age category, per distance: among all results on the distance by runners in the category
        var categoryRanks = rules.RankBasis == ChallengeRankBasis.AgeCategory
            ? CategoryRanksByDistance(rules, results)
            : null;

        var standings = hitsByParticipant.Select(entry =>
        {
            var hits = entry.Value;
            var result = hits[0].Result;
            int OverallPoints(Hit hit) => PointsFor(rules, rules.RankBasis == ChallengeRankBasis.Gender ? hit.Result.GenderRanking : hit.Result.OverallRanking);

            var score = Score(rules, hits, OverallPoints);
            var target = CompletionTarget(rules);
            var completedAt = target is null ? null : CompletedAt(rules, hits, OverallPoints, target.Value);

            var elements = hits.GroupBy(h => h.ElementId)
                .Select(g => new ElementProgress(g.Key, g.Count(), rules.ScoringMode == ChallengeScoringMode.Points ? g.Sum(OverallPoints) : 0))
                .OrderBy(e => e.ElementId)
                .ToList();

            var categories = rules.AgeCategories
                .Where(c => InCategory(c, rules.Season, result.Gender, result.Birthdate))
                .Select(c => (Category: c, Score: categoryRanks is null
                    ? score
                    : Score(rules, hits, hit => PointsFor(rules, categoryRanks[(c.Id, hit.Result.RaceDistanceId)][(hit.Result.ParticipantId, hit.Result.RaceEditionId)]))))
                .ToList();

            return new
            {
                ParticipantId = entry.Key,
                Score = score,
                CompletedAt = completedAt,
                ResultCount = hits.Select(h => h.RaceEditionId).Distinct().Count(),
                Elements = elements,
                Categories = categories
            };
        }).ToList();

        var overallRankings = CompetitionRanking(standings, s => s.Score, s => s.ParticipantId);
        var categoryRankings = rules.AgeCategories.ToDictionary(c => c.Id, c => CompetitionRanking(
            standings.SelectMany(s => s.Categories.Where(x => x.Category.Id == c.Id).Select(x => (s.ParticipantId, x.Score))).ToList(),
            x => x.Score, x => x.ParticipantId));

        return standings
            .Select(s => new Standing(
                s.ParticipantId,
                s.Score,
                overallRankings[s.ParticipantId],
                s.CompletedAt is not null,
                s.CompletedAt,
                s.ResultCount,
                s.Elements,
                s.Categories.Select(x => new CategoryRanking(x.Category.Id, x.Score, categoryRankings[x.Category.Id][s.ParticipantId])).ToList()))
            .OrderBy(s => s.OverallRanking).ThenBy(s => s.ParticipantId)
            .ToList();
    }

    private static bool Matches(ElementRule element, ResultRow result) =>
        element.RaceDistanceId == result.RaceDistanceId
        || element.RaceEditionId == result.RaceEditionId
        || element.RaceId == result.RaceId
        || (element.ProvinceId is not null && element.ProvinceId == result.ProvinceId);

    // The age is the one the participant turns in the season
    public static bool InCategory(AgeCategoryRule category, int? season, Gender gender, DateOnly birthdate)
    {
        if (category.Gender is not null && category.Gender != gender)
        {
            return false;
        }
        if (category.MinAge is null && category.MaxAge is null)
        {
            return true;
        }
        if (season is null)
        {
            return false;
        }
        var age = season.Value - birthdate.Year;
        return (category.MinAge is null || age >= category.MinAge) && (category.MaxAge is null || age <= category.MaxAge);
    }

    private static int Score(Rules rules, IReadOnlyCollection<Hit> hits, Func<Hit, int> points)
    {
        switch (rules.ScoringMode)
        {
            case ChallengeScoringMode.Rounds:
                // Every element must be done once per round; the element done least decides
                var editionsPerElement = hits.GroupBy(h => h.ElementId).ToDictionary(g => g.Key, g => g.Count());
                return rules.Elements.Min(e => editionsPerElement.GetValueOrDefault(e.Id));
            case ChallengeScoringMode.Collect:
                return hits.Select(h => h.ElementId).Distinct().Count();
            case ChallengeScoringMode.Points:
                var all = hits.Select(points).OrderByDescending(p => p);
                return (rules.BestOf is { } bestOf ? all.Take(bestOf) : all).Sum();
            default:
                throw new ArgumentOutOfRangeException(nameof(rules), rules.ScoringMode, null);
        }
    }

    private static int? CompletionTarget(Rules rules) => rules.ScoringMode switch
    {
        ChallengeScoringMode.Rounds => rules.CompletionTarget ?? 1,
        ChallengeScoringMode.Collect => rules.CompletionTarget ?? rules.Elements.Count,
        _ => rules.CompletionTarget
    };

    // The first race date on which the results so far reach the target
    private static DateOnly? CompletedAt(Rules rules, List<Hit> hits, Func<Hit, int> points, int target)
    {
        foreach (var date in hits.Select(h => h.Date).Distinct().Order())
        {
            if (Score(rules, hits.Where(h => h.Date <= date).ToList(), points) >= target)
            {
                return date;
            }
        }
        return null;
    }

    private static int PointsFor(Rules rules, int rank) =>
        rules.PointsByRank.TryGetValue(rank, out var points) ? points : rules.ParticipationPoints ?? 0;

    // (category, distance) -> (participant, edition) -> rank among the category's runners on that distance
    private static Dictionary<(int CategoryId, int DistanceId), Dictionary<(int ParticipantId, int EditionId), int>> CategoryRanksByDistance(
        Rules rules, IReadOnlyCollection<ResultRow> results)
    {
        var ranks = new Dictionary<(int, int), Dictionary<(int, int), int>>();
        foreach (var category in rules.AgeCategories)
        {
            foreach (var distance in results.GroupBy(r => r.RaceDistanceId))
            {
                var inCategory = distance.Where(r => InCategory(category, rules.Season, r.Gender, r.Birthdate)).ToList();
                // Ties in the overall ranking share the rank in the category too
                ranks[(category.Id, distance.Key)] = inCategory
                    .GroupBy(r => (r.ParticipantId, r.RaceEditionId))
                    .ToDictionary(g => g.Key, g => 1 + inCategory.Count(other => other.OverallRanking < g.Min(r => r.OverallRanking)));
            }
        }
        // Hits on a distance whose participant isn't in the category have no rank there; they only occur for categories the
        // participant is in, so every lookup made by Calculate exists
        return ranks;
    }

    // 1, 2, 2, 4: ties share a place, highest score first
    private static Dictionary<int, int> CompetitionRanking<T>(IReadOnlyCollection<T> items, Func<T, int> score, Func<T, int> participantId)
    {
        var ranking = new Dictionary<int, int>();
        var ordered = items.OrderByDescending(score).ToList();
        for (var i = 0; i < ordered.Count; i++)
        {
            ranking[participantId(ordered[i])] = i > 0 && score(ordered[i]) == score(ordered[i - 1])
                ? ranking[participantId(ordered[i - 1])]
                : i + 1;
        }
        return ranking;
    }
}
