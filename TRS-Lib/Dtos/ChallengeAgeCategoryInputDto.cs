using System.ComponentModel.DataAnnotations;
using TRS_Lib.Models;
using TRS_Lib.Validation;

namespace TRS_Lib.Dtos;

public class ChallengeAgeCategoryInputDto : IValidatableObject
{
    /// <summary>The id of one of the challenge's current categories, to update it. Leave out (or 0) to add a category.</summary>
    /// <example>3</example>
    [Range(0, int.MaxValue)]
    public int? Id { get; set; }

    /// <summary>The name per language, at most 100 characters, e.g. "K40". Swedish is required.</summary>
    [Required, LocalizedMaxLength(100)]
    public required LocalizedTextDto Name { get; set; }

    /// <summary>Only this gender; leave out for all genders.</summary>
    /// <example>Female</example>
    public Gender? Gender { get; set; }

    /// <summary>The lowest age, included: the age the runner turns in the challenge's season. Leave out for no limit.</summary>
    /// <example>40</example>
    [Range(0, 150)]
    public int? MinAge { get; set; }

    /// <summary>The highest age, included. Leave out for no limit.</summary>
    /// <example>44</example>
    [Range(0, 150)]
    public int? MaxAge { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinAge > MaxAge)
        {
            yield return new ValidationResult("MinAge must not be more than MaxAge.", [nameof(MinAge)]);
        }
    }
}
