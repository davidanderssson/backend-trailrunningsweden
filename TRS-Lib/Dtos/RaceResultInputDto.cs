using System.ComponentModel.DataAnnotations;
using TRS_Lib.Models;
using TRS_Lib.Services;

namespace TRS_Lib.Dtos;

public class RaceResultInputDto : IValidatableObject
{
    /// <summary>Placing on the distance, from 1. Ties may share a placing.</summary>
    /// <example>12</example>
    [Required, Range(1, int.MaxValue)]
    public int? OverallRanking { get; set; }

    /// <summary>Placing on the distance among runners of the same gender, from 1.</summary>
    /// <example>3</example>
    [Required, Range(1, int.MaxValue)]
    public int? GenderRanking { get; set; }

    /// <example>Anna</example>
    [Required, MaxLength(100)]
    public required string FirstName { get; set; }

    /// <example>Svensson</example>
    [Required, MaxLength(100)]
    public required string LastName { get; set; }

    /// <summary>"Unknown", "Male", "Female" or "Other".</summary>
    /// <example>Female</example>
    // Nullable so that a missing value is rejected instead of becoming Unknown
    [Required]
    public Gender? Gender { get; set; }

    /// <summary>Date of birth, YYYY-MM-DD. Not returned by the API; results show the birth year.</summary>
    /// <example>1988-04-12</example>
    [Required]
    public DateOnly? Birthdate { get; set; }

    /// <summary>ISO 3166-1 alpha-3 country code, in capitals.</summary>
    /// <example>SWE</example>
    [Required]
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "The nationality must be an ISO 3166-1 alpha-3 code in capitals, e.g. SWE.")]
    public required string Nationality { get; set; }

    /// <summary>Optional. Text, since some races use bibs like "A12".</summary>
    /// <example>1234</example>
    [MaxLength(20)]
    public string? BibNumber { get; set; }

    /// <summary>Optional.</summary>
    /// <example>Kramfors</example>
    [MaxLength(100)]
    public string? City { get; set; }

    /// <summary>Optional.</summary>
    /// <example>Team Höga Kusten</example>
    [MaxLength(200)]
    public string? Team { get; set; }

    /// <summary>Optional.</summary>
    /// <example>Kramfors IK</example>
    [MaxLength(200)]
    public string? Club { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Participants are matched on the normalized names, so they need at least one letter or digit
        if (!string.IsNullOrWhiteSpace(FirstName) && NameNormalizer.Normalize(FirstName).Length == 0)
        {
            yield return new ValidationResult("The first name must contain a letter.", [nameof(FirstName)]);
        }
        if (!string.IsNullOrWhiteSpace(LastName) && NameNormalizer.Normalize(LastName).Length == 0)
        {
            yield return new ValidationResult("The last name must contain a letter.", [nameof(LastName)]);
        }
        if (Birthdate is { } birthdate && (birthdate.Year < 1900 || birthdate > DateOnly.FromDateTime(DateTime.UtcNow)))
        {
            yield return new ValidationResult("The birthdate must be between 1900 and today.", [nameof(Birthdate)]);
        }
    }
}
