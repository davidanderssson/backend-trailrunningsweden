using Microsoft.EntityFrameworkCore;
using TRS_Lib.Data;
using TRS_Lib.Dtos;
using TRS_Lib.Models;
using TRS_Lib.Services;

namespace TRS_Lib.Repositories;

public class RaceResultRepository(TrsDbContext db) : IRaceResultRepository
{
    public Task<List<RaceResultDto>> ListAsync(int raceEditionId, int? raceDistanceId, CancellationToken cancellationToken = default)
    {
        var results = db.RaceResults.Where(r => r.RaceEditionId == raceEditionId);
        if (raceDistanceId is not null)
        {
            results = results.Where(r => r.RaceDistanceId == raceDistanceId);
        }

        return results
            .OrderBy(r => r.RaceDistance!.Position).ThenBy(r => r.RaceDistanceId)
            .ThenBy(r => r.OverallRanking).ThenBy(r => r.Id)
            .Select(r => new RaceResultDto
            {
                Id = r.Id,
                RaceDistanceId = r.RaceDistanceId,
                ParticipantId = r.ParticipantId,
                OverallRanking = r.OverallRanking,
                GenderRanking = r.GenderRanking,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Gender = r.Gender,
                BirthYear = r.Birthdate.Year,
                Nationality = r.Nationality,
                BibNumber = r.BibNumber,
                City = r.City,
                Team = r.Team,
                Club = r.Club
            })
            .ToListAsync(cancellationToken);
    }

    public async Task ReplaceAsync(int raceEditionId, int raceDistanceId, IReadOnlyCollection<RaceResultInputDto> results, CancellationToken cancellationToken = default)
    {
        var imported = results.Select(r => new
        {
            Input = r,
            FirstName = r.FirstName.Trim(),
            LastName = r.LastName.Trim(),
            NormalizedFirstName = NameNormalizer.Normalize(r.FirstName),
            NormalizedLastName = NameNormalizer.Normalize(r.LastName),
            Birthdate = r.Birthdate!.Value,
            Gender = r.Gender!.Value
        }).ToList();

        // All or nothing: a failed import leaves the previous results
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var previousParticipantIds = await db.RaceResults.Where(r => r.RaceDistanceId == raceDistanceId)
            .Select(r => r.ParticipantId).Distinct().ToListAsync(cancellationToken);
        await db.RaceResults.Where(r => r.RaceDistanceId == raceDistanceId).ExecuteDeleteAsync(cancellationToken);

        // Creates the participants that don't exist yet. ON CONFLICT skips existing ones, also those another import
        // creates at the same time. The names are taken from the first result for each participant.
        var newParticipants = imported
            .DistinctBy(r => (r.NormalizedFirstName, r.NormalizedLastName, r.Birthdate))
            .ToList();
        var firstNames = newParticipants.Select(p => p.FirstName).ToArray();
        var lastNames = newParticipants.Select(p => p.LastName).ToArray();
        var normalizedFirstNames = newParticipants.Select(p => p.NormalizedFirstName).ToArray();
        var normalizedLastNames = newParticipants.Select(p => p.NormalizedLastName).ToArray();
        var birthdates = newParticipants.Select(p => p.Birthdate).ToArray();
        var genders = newParticipants.Select(p => p.Gender.ToString()).ToArray();
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Participants" ("FirstName", "LastName", "NormalizedFirstName", "NormalizedLastName", "Birthdate", "Gender")
            SELECT * FROM unnest({firstNames}, {lastNames}, {normalizedFirstNames}, {normalizedLastNames}, {birthdates}, {genders})
            ON CONFLICT ("NormalizedLastName", "NormalizedFirstName", "Birthdate") DO NOTHING
            """, cancellationToken);

        // Finds them all by last name and birthdate, then matches the full key here
        var lastNameSet = normalizedLastNames.Distinct().ToList();
        var birthdateSet = birthdates.Distinct().ToList();
        var participantIds = (await db.Participants
                .Where(p => lastNameSet.Contains(p.NormalizedLastName) && birthdateSet.Contains(p.Birthdate))
                .Select(p => new { p.Id, p.NormalizedFirstName, p.NormalizedLastName, p.Birthdate })
                .ToListAsync(cancellationToken))
            .ToDictionary(p => (p.NormalizedFirstName, p.NormalizedLastName, p.Birthdate), p => p.Id);

        // Existing participants take a known gender from this import (new ones already have it)
        var known = imported
            .Where(r => r.Gender != Gender.Unknown)
            .DistinctBy(r => (r.NormalizedFirstName, r.NormalizedLastName, r.Birthdate))
            .ToList();
        var knownIds = known.Select(r => participantIds[(r.NormalizedFirstName, r.NormalizedLastName, r.Birthdate)]).ToArray();
        var knownGenders = known.Select(r => r.Gender.ToString()).ToArray();
        await db.Database.ExecuteSqlAsync($"""
            UPDATE "Participants" p SET "Gender" = v.gender
            FROM unnest({knownIds}, {knownGenders}) AS v(id, gender)
            WHERE p."Id" = v.id AND p."Gender" <> v.gender
            """, cancellationToken);

        db.RaceResults.AddRange(imported.Select(r => new RaceResult
        {
            RaceEditionId = raceEditionId,
            RaceDistanceId = raceDistanceId,
            ParticipantId = participantIds[(r.NormalizedFirstName, r.NormalizedLastName, r.Birthdate)],
            OverallRanking = r.Input.OverallRanking!.Value,
            GenderRanking = r.Input.GenderRanking!.Value,
            FirstName = r.FirstName,
            LastName = r.LastName,
            NormalizedFirstName = r.NormalizedFirstName,
            NormalizedLastName = r.NormalizedLastName,
            Gender = r.Input.Gender!.Value,
            Birthdate = r.Birthdate,
            Nationality = r.Input.Nationality,
            BibNumber = NullIfBlank(r.Input.BibNumber),
            City = NullIfBlank(r.Input.City),
            Team = NullIfBlank(r.Input.Team),
            Club = NullIfBlank(r.Input.Club)
        }));
        await db.SaveChangesAsync(cancellationToken);

        // Participants that only had the replaced results, e.g. from a misspelled name in an earlier import
        await db.Participants
            .Where(p => previousParticipantIds.Contains(p.Id) && !p.Results.Any())
            .ExecuteDeleteAsync(cancellationToken);

        await db.MarkChallengeStandingsStaleAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public Task<List<int>> FindDistancesWithResultsAsync(IEnumerable<int> raceDistanceIds, CancellationToken cancellationToken = default)
    {
        var ids = raceDistanceIds.Distinct().ToList();
        return db.RaceResults.Where(r => ids.Contains(r.RaceDistanceId)).Select(r => r.RaceDistanceId).Distinct().ToListAsync(cancellationToken);
    }

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
