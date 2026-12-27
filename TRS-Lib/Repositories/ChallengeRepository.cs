using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Services;

namespace TRS_Lib.Repositories;

public class ChallengeRepository(TrsDbContext db) : IChallengeRepository
{
    private static readonly StringComparer SwedishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sv-SE"), ignoreCase: true);
    // Race dates and the From/To period are Swedish dates
    private static readonly TimeZoneInfo SwedishTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");
    // Identifies the advisory locks that keep two calculations of the same challenge apart
    private const int StandingsLockSpace = 7342;

    public async Task<List<ChallengeDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var challenges = await Load(db.Challenges).ToListAsync(cancellationToken);
        return challenges.Select(ToDto).OrderBy(c => c.Name.Sv, SwedishOrder).ThenBy(c => c.Id).ToList();
    }

    public async Task<ChallengeDto?> FindAsync(int id, CancellationToken cancellationToken = default)
    {
        var challenge = await Load(db.Challenges.Where(c => c.Id == id)).FirstOrDefaultAsync(cancellationToken);
        return challenge is null ? null : ToDto(challenge);
    }

    public async Task<ChallengeDto?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var challenge = await Load(db.Challenges.Where(c =>
                c.Slug.Sv == slug || c.Slug.En == slug || c.Slug.Da == slug || c.Slug.No == slug || c.Slug.Fi == slug))
            .FirstOrDefaultAsync(cancellationToken);
        return challenge is null ? null : ToDto(challenge);
    }

    public async Task<ChallengeDto> CreateAsync(ChallengeInputDto input, CancellationToken cancellationToken = default)
    {
        var challenge = new Challenge { Name = input.Name.ToModel(), Slug = input.Slug.ToModel() };
        Apply(challenge, input);
        db.Challenges.Add(challenge);
        await db.SaveChangesAsync(cancellationToken);
        return (await FindAsync(challenge.Id, cancellationToken))!;
    }

    public async Task<bool> UpdateAsync(int id, ChallengeInputDto input, CancellationToken cancellationToken = default)
    {
        var challenge = await db.Challenges
            .Include(c => c.Elements).Include(c => c.PointsScale).Include(c => c.AgeCategories)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (challenge is null)
        {
            return false;
        }

        Apply(challenge, input);
        challenge.StandingsVersion++;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Challenges.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }

    public Task<bool> SlugInUseAsync(LocalizedTextDto slug, int? exceptId, CancellationToken cancellationToken = default)
    {
        var s = slug.ToModel();
        var slugs = new[] { s.Sv, s.En, s.Da, s.No, s.Fi }.OfType<string>().Distinct().ToList();
        return db.Challenges.AnyAsync(c => c.Id != exceptId && (
            slugs.Contains(c.Slug.Sv) || slugs.Contains(c.Slug.En!) || slugs.Contains(c.Slug.Da!) ||
            slugs.Contains(c.Slug.No!) || slugs.Contains(c.Slug.Fi!)), cancellationToken);
    }

    public async Task<string?> FindMissingReferencesAsync(IReadOnlyCollection<ChallengeElementInputDto> elements, CancellationToken cancellationToken = default)
    {
        static List<int> Ids(IEnumerable<int?> ids) => ids.OfType<int>().Distinct().ToList();
        var raceIds = Ids(elements.Select(e => e.RaceId));
        var editionIds = Ids(elements.Select(e => e.RaceEditionId));
        var distanceIds = Ids(elements.Select(e => e.RaceDistanceId));
        var provinceIds = Ids(elements.Select(e => e.ProvinceId));

        var missingRaces = raceIds.Except(await db.Races.Where(r => raceIds.Contains(r.Id)).Select(r => r.Id).ToListAsync(cancellationToken)).ToList();
        if (missingRaces.Count > 0)
        {
            return $"Race {string.Join(", ", missingRaces)} does not exist.";
        }
        var missingEditions = editionIds.Except(await db.RaceEditions.Where(e => editionIds.Contains(e.Id)).Select(e => e.Id).ToListAsync(cancellationToken)).ToList();
        if (missingEditions.Count > 0)
        {
            return $"Race edition {string.Join(", ", missingEditions)} does not exist.";
        }
        var missingDistances = distanceIds.Except(await db.RaceDistances.Where(d => distanceIds.Contains(d.Id)).Select(d => d.Id).ToListAsync(cancellationToken)).ToList();
        if (missingDistances.Count > 0)
        {
            return $"Race distance {string.Join(", ", missingDistances)} does not exist.";
        }
        var missingProvinces = provinceIds.Except(await db.Provinces.Where(p => provinceIds.Contains(p.Id)).Select(p => p.Id).ToListAsync(cancellationToken)).ToList();
        return missingProvinces.Count > 0 ? $"Province {string.Join(", ", missingProvinces)} does not exist." : null;
    }

    public Task<List<int>> FindAgeCategoryIdsAsync(int challengeId, CancellationToken cancellationToken = default)
    {
        return db.ChallengeAgeCategories.Where(c => c.ChallengeId == challengeId).Select(c => c.Id).ToListAsync(cancellationToken);
    }

    public async Task<ChallengeLeaderboardDto?> GetLeaderboardAsync(
        int id, int? ageCategoryId, bool completedOnly, int skip, int take, CancellationToken cancellationToken = default)
    {
        var challenge = await db.Challenges.Where(c => c.Id == id)
            .Select(c => new { c.StandingsUpdatedAt, Pending = c.StandingsVersion != c.StandingsCalculatedVersion })
            .FirstOrDefaultAsync(cancellationToken);
        if (challenge is null)
        {
            return null;
        }

        int total;
        List<ChallengeLeaderboardEntryDto> entries;
        if (ageCategoryId is null)
        {
            var standings = db.ChallengeParticipants.Where(s => s.ChallengeId == id && (!completedOnly || s.Completed));
            total = await standings.CountAsync(cancellationToken);
            entries = await standings
                .OrderBy(s => s.OverallRanking).ThenBy(s => s.Participant!.LastName).ThenBy(s => s.Participant!.FirstName).ThenBy(s => s.ParticipantId)
                .Skip(skip).Take(take)
                .Select(s => new ChallengeLeaderboardEntryDto
                {
                    ParticipantId = s.ParticipantId,
                    FirstName = s.Participant!.FirstName,
                    LastName = s.Participant.LastName,
                    Gender = s.Participant.Gender,
                    BirthYear = s.Participant.Birthdate.Year,
                    Score = s.Score,
                    OverallRanking = s.OverallRanking,
                    Completed = s.Completed,
                    CompletedAt = s.CompletedAt,
                    ResultCount = s.ResultCount
                })
                .ToListAsync(cancellationToken);
        }
        else
        {
            var rankings = db.ChallengeAgeCategoryRankings
                .Where(r => r.ChallengeAgeCategoryId == ageCategoryId && r.ChallengeId == id && (!completedOnly || r.ChallengeParticipant!.Completed));
            total = await rankings.CountAsync(cancellationToken);
            entries = await rankings
                .OrderBy(r => r.Ranking).ThenBy(r => r.ChallengeParticipant!.Participant!.LastName)
                .ThenBy(r => r.ChallengeParticipant!.Participant!.FirstName).ThenBy(r => r.ParticipantId)
                .Skip(skip).Take(take)
                .Select(r => new ChallengeLeaderboardEntryDto
                {
                    ParticipantId = r.ParticipantId,
                    FirstName = r.ChallengeParticipant!.Participant!.FirstName,
                    LastName = r.ChallengeParticipant.Participant.LastName,
                    Gender = r.ChallengeParticipant.Participant.Gender,
                    BirthYear = r.ChallengeParticipant.Participant.Birthdate.Year,
                    Score = r.ChallengeParticipant.Score,
                    OverallRanking = r.ChallengeParticipant.OverallRanking,
                    AgeGroupScore = r.Score,
                    AgeGroupRanking = r.Ranking,
                    Completed = r.ChallengeParticipant.Completed,
                    CompletedAt = r.ChallengeParticipant.CompletedAt,
                    ResultCount = r.ChallengeParticipant.ResultCount
                })
                .ToListAsync(cancellationToken);
        }

        return new ChallengeLeaderboardDto
        {
            Total = total,
            StandingsUpdatedAt = challenge.StandingsUpdatedAt,
            StandingsPending = challenge.Pending,
            Entries = entries
        };
    }

    public async Task<ChallengeParticipantDto?> FindParticipantAsync(int id, int participantId, CancellationToken cancellationToken = default)
    {
        var standing = await db.ChallengeParticipants
            .Where(s => s.ChallengeId == id && s.ParticipantId == participantId)
            .Include(s => s.Participant)
            .Include(s => s.Elements)
            .Include(s => s.AgeCategoryRankings).ThenInclude(r => r.ChallengeAgeCategory)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);
        if (standing is null)
        {
            return null;
        }

        var elementIds = await db.ChallengeElements.Where(e => e.ChallengeId == id).OrderBy(e => e.Id).Select(e => e.Id).ToListAsync(cancellationToken);
        var progress = standing.Elements.ToDictionary(e => e.ChallengeElementId);
        return new ChallengeParticipantDto
        {
            ParticipantId = standing.ParticipantId,
            FirstName = standing.Participant!.FirstName,
            LastName = standing.Participant.LastName,
            Gender = standing.Participant.Gender,
            BirthYear = standing.Participant.Birthdate.Year,
            Score = standing.Score,
            OverallRanking = standing.OverallRanking,
            Completed = standing.Completed,
            CompletedAt = standing.CompletedAt,
            ResultCount = standing.ResultCount,
            Elements = elementIds.Select(elementId => new ChallengeParticipantElementDto
            {
                ElementId = elementId,
                Hits = progress.GetValueOrDefault(elementId)?.Hits ?? 0,
                Points = progress.GetValueOrDefault(elementId)?.Points ?? 0
            }).ToList(),
            AgeCategories = standing.AgeCategoryRankings
                .OrderBy(r => r.ChallengeAgeCategory!.Position)
                .Select(r => new ChallengeParticipantAgeCategoryDto
                {
                    AgeCategoryId = r.ChallengeAgeCategoryId,
                    Name = LocalizedTextDto.From(r.ChallengeAgeCategory!.Name)!,
                    Score = r.Score,
                    Ranking = r.Ranking
                }).ToList()
        };
    }

    public Task<bool> UsesRaceAsync(int raceId, CancellationToken cancellationToken = default)
    {
        return db.ChallengeElements.AnyAsync(e => e.RaceId == raceId, cancellationToken);
    }

    public Task<bool> UsesProvinceAsync(int provinceId, CancellationToken cancellationToken = default)
    {
        return db.ChallengeElements.AnyAsync(e => e.ProvinceId == provinceId, cancellationToken);
    }

    public Task<bool> UsesRaceEditionAsync(int raceEditionId, CancellationToken cancellationToken = default)
    {
        return db.ChallengeElements.AnyAsync(e => e.RaceEditionId == raceEditionId || e.RaceDistance!.RaceEditionId == raceEditionId, cancellationToken);
    }

    public Task<List<int>> FindDistancesInChallengesAsync(IEnumerable<int> raceDistanceIds, CancellationToken cancellationToken = default)
    {
        var ids = raceDistanceIds.Distinct().ToList();
        return db.ChallengeElements.Where(e => e.RaceDistanceId != null && ids.Contains(e.RaceDistanceId.Value))
            .Select(e => e.RaceDistanceId!.Value).Distinct().ToListAsync(cancellationToken);
    }

    public Task<List<int>> FindStaleAsync(CancellationToken cancellationToken = default)
    {
        return db.Challenges.Where(c => c.StandingsVersion != c.StandingsCalculatedVersion).Select(c => c.Id).ToListAsync(cancellationToken);
    }

    public async Task RecalculateAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        // Another instance calculating the same challenge waits here until this one is done
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({StandingsLockSpace}, {id})", cancellationToken);

        // The version is read before the results, so a change made while calculating keeps the challenge stale
        var challenge = await db.Challenges.AsNoTracking()
            .Include(c => c.Elements).Include(c => c.PointsScale).Include(c => c.AgeCategories)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (challenge is null)
        {
            return;
        }

        var rules = new ChallengeStandingsCalculator.Rules(
            challenge.ScoringMode,
            challenge.RankBasis,
            challenge.BestOf,
            challenge.ParticipationPoints,
            challenge.CompletionTarget,
            challenge.Season,
            challenge.Elements.Select(e => new ChallengeStandingsCalculator.ElementRule(e.Id, e.RaceId, e.RaceEditionId, e.RaceDistanceId, e.ProvinceId)).ToList(),
            challenge.PointsScale.ToDictionary(r => r.Rank, r => r.Points),
            challenge.AgeCategories.Select(c => new ChallengeStandingsCalculator.AgeCategoryRule(c.Id, c.Gender, c.MinAge, c.MaxAge)).ToList());

        var standings = ChallengeStandingsCalculator.Calculate(rules, await LoadResultsAsync(challenge, cancellationToken));

        // Removes the participants' element progress and age category rankings too (cascade)
        await db.ChallengeParticipants.Where(s => s.ChallengeId == id).ExecuteDeleteAsync(cancellationToken);
        db.ChallengeParticipants.AddRange(standings.Select(s => new ChallengeParticipant
        {
            ChallengeId = id,
            ParticipantId = s.ParticipantId,
            Score = s.Score,
            OverallRanking = s.OverallRanking,
            Completed = s.Completed,
            CompletedAt = s.CompletedAt,
            ResultCount = s.ResultCount,
            Elements = s.Elements.Select(e => new ChallengeParticipantElement
            {
                ChallengeId = id, ParticipantId = s.ParticipantId, ChallengeElementId = e.ElementId, Hits = e.Hits, Points = e.Points
            }).ToList(),
            AgeCategoryRankings = s.AgeCategories.Select(c => new ChallengeAgeCategoryRanking
            {
                ChallengeAgeCategoryId = c.AgeCategoryId, ChallengeId = id, ParticipantId = s.ParticipantId, Score = c.Score, Ranking = c.Ranking
            }).ToList()
        }));
        await db.SaveChangesAsync(cancellationToken);
        db.ChangeTracker.Clear();

        var participantCount = standings.Count;
        var completedCount = standings.Count(s => s.Completed);
        var now = DateTimeOffset.UtcNow;
        await db.Challenges.Where(c => c.Id == id).ExecuteUpdateAsync(s => s
            .SetProperty(c => c.StandingsCalculatedVersion, challenge.StandingsVersion)
            .SetProperty(c => c.StandingsUpdatedAt, now)
            .SetProperty(c => c.ParticipantCount, participantCount)
            .SetProperty(c => c.CompletedCount, completedCount), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    // The results of published race editions that hit any of the challenge's elements, within its period
    private async Task<List<ChallengeStandingsCalculator.ResultRow>> LoadResultsAsync(Challenge challenge, CancellationToken cancellationToken)
    {
        var raceIds = challenge.Elements.Where(e => e.RaceId != null).Select(e => e.RaceId!.Value).ToList();
        var editionIds = challenge.Elements.Where(e => e.RaceEditionId != null).Select(e => e.RaceEditionId!.Value).ToList();
        var distanceIds = challenge.Elements.Where(e => e.RaceDistanceId != null).Select(e => e.RaceDistanceId!.Value).ToList();
        var provinceIds = challenge.Elements.Where(e => e.ProvinceId != null).Select(e => e.ProvinceId!.Value).ToList();

        var rows = await db.RaceResults
            .Where(r => r.RaceEdition!.Status == EventStatus.Published && (
                distanceIds.Contains(r.RaceDistanceId) ||
                editionIds.Contains(r.RaceEditionId) ||
                raceIds.Contains(r.RaceEdition.RaceId) ||
                (r.RaceEdition.ProvinceId != null && provinceIds.Contains(r.RaceEdition.ProvinceId.Value))))
            .Select(r => new
            {
                r.ParticipantId,
                r.RaceEditionId,
                r.RaceDistanceId,
                r.RaceEdition!.RaceId,
                r.RaceEdition.ProvinceId,
                r.RaceEdition.StartAt,
                r.OverallRanking,
                r.GenderRanking,
                r.Participant!.Gender,
                r.Participant.Birthdate
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new ChallengeStandingsCalculator.ResultRow(
                r.ParticipantId, r.RaceEditionId, r.RaceDistanceId, r.RaceId, r.ProvinceId,
                DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(r.StartAt, SwedishTime).DateTime),
                r.OverallRanking, r.GenderRanking, r.Gender, r.Birthdate))
            .Where(r => (challenge.From is null || r.Date >= challenge.From) && (challenge.To is null || r.Date <= challenge.To))
            .ToList();
    }

    private static void Apply(Challenge challenge, ChallengeInputDto input)
    {
        challenge.Name = input.Name.ToModel();
        challenge.Slug = input.Slug.ToModel();
        challenge.DescriptionMarkdown = input.DescriptionMarkdown?.ToModel();
        challenge.Status = input.Status!.Value;
        challenge.ScoringMode = input.ScoringMode!.Value;
        challenge.RankBasis = input.RankBasis;
        challenge.BestOf = input.BestOf;
        challenge.ParticipationPoints = input.ParticipationPoints;
        challenge.CompletionTarget = input.CompletionTarget;
        challenge.Season = input.Season;
        challenge.From = input.From;
        challenge.To = input.To;

        // Elements that stay keep their ids (and the participants' progress on them until the next calculation)
        var wanted = input.Elements.Select(e => (e.RaceId, e.RaceEditionId, e.RaceDistanceId, e.ProvinceId)).ToHashSet();
        challenge.Elements.RemoveAll(e => !wanted.Contains((e.RaceId, e.RaceEditionId, e.RaceDistanceId, e.ProvinceId)));
        challenge.Elements.AddRange(wanted
            .Where(w => !challenge.Elements.Any(e => (e.RaceId, e.RaceEditionId, e.RaceDistanceId, e.ProvinceId) == w))
            .Select(w => new ChallengeElement { RaceId = w.RaceId, RaceEditionId = w.RaceEditionId, RaceDistanceId = w.RaceDistanceId, ProvinceId = w.ProvinceId }));

        // Keeps the rows that stay, so the same key isn't deleted and inserted again
        var points = input.PointsScale.ToDictionary(r => r.Rank!.Value, r => r.Points!.Value);
        challenge.PointsScale.RemoveAll(r => !points.ContainsKey(r.Rank));
        foreach (var row in challenge.PointsScale)
        {
            row.Points = points[row.Rank];
        }
        challenge.PointsScale.AddRange(points
            .Where(p => !challenge.PointsScale.Any(r => r.Rank == p.Key))
            .Select(p => new ChallengePointsScaleRow { Rank = p.Key, Points = p.Value }));

        // Categories with the id of a current category are updated and keep their id; the rest are new
        var keptIds = input.AgeCategories.Where(c => c.Id > 0).Select(c => c.Id!.Value).ToHashSet();
        challenge.AgeCategories.RemoveAll(c => !keptIds.Contains(c.Id));
        for (var position = 0; position < input.AgeCategories.Count; position++)
        {
            var c = input.AgeCategories[position];
            var category = c.Id > 0 ? challenge.AgeCategories.First(x => x.Id == c.Id) : null;
            if (category is null)
            {
                category = new ChallengeAgeCategory { Name = c.Name.ToModel() };
                challenge.AgeCategories.Add(category);
            }
            category.Name = c.Name.ToModel();
            category.Gender = c.Gender;
            category.MinAge = c.MinAge;
            category.MaxAge = c.MaxAge;
            category.Position = position;
        }
    }

    private IQueryable<Challenge> Load(IQueryable<Challenge> challenges)
    {
        return challenges.AsNoTracking()
            .Include(c => c.Elements).ThenInclude(e => e.Race)
            .Include(c => c.Elements).ThenInclude(e => e.RaceEdition)
            .Include(c => c.Elements).ThenInclude(e => e.RaceDistance).ThenInclude(d => d!.RaceEdition)
            .Include(c => c.Elements).ThenInclude(e => e.Province)
            .Include(c => c.PointsScale)
            .Include(c => c.AgeCategories)
            .AsSplitQuery();
    }

    private static ChallengeDto ToDto(Challenge c) => new()
    {
        Id = c.Id,
        Name = LocalizedTextDto.From(c.Name)!,
        Slug = LocalizedTextDto.From(c.Slug)!,
        DescriptionMarkdown = LocalizedTextDto.From(c.DescriptionMarkdown),
        Status = c.Status,
        ScoringMode = c.ScoringMode,
        RankBasis = c.RankBasis,
        BestOf = c.BestOf,
        ParticipationPoints = c.ParticipationPoints,
        CompletionTarget = c.CompletionTarget,
        Season = c.Season,
        From = c.From,
        To = c.To,
        Elements = c.Elements.OrderBy(e => e.Id).Select(e => new ChallengeElementDto
        {
            Id = e.Id,
            RaceId = e.RaceId,
            RaceEditionId = e.RaceEditionId,
            RaceDistanceId = e.RaceDistanceId,
            ProvinceId = e.ProvinceId,
            Name = LocalizedTextDto.From(e.Race?.Name ?? e.RaceEdition?.Name ?? e.RaceDistance?.Name ?? e.Province?.Name)!,
            RaceEditionName = LocalizedTextDto.From(e.RaceDistance?.RaceEdition?.Name)
        }).ToList(),
        PointsScale = c.PointsScale.OrderBy(r => r.Rank).Select(r => new ChallengePointsScaleRowDto { Rank = r.Rank, Points = r.Points }).ToList(),
        AgeCategories = c.AgeCategories.OrderBy(a => a.Position).Select(a => new ChallengeAgeCategoryDto
        {
            Id = a.Id,
            Name = LocalizedTextDto.From(a.Name)!,
            Gender = a.Gender,
            MinAge = a.MinAge,
            MaxAge = a.MaxAge
        }).ToList(),
        ParticipantCount = c.ParticipantCount,
        CompletedCount = c.CompletedCount,
        StandingsUpdatedAt = c.StandingsUpdatedAt,
        StandingsPending = c.StandingsVersion != c.StandingsCalculatedVersion
    };
}
