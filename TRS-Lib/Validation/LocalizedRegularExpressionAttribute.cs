using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using TRS_Lib.Dtos;

namespace TRS_Lib.Validation;

// Every language of a LocalizedTextDto that is set must match the pattern in full
[AttributeUsage(AttributeTargets.Property)]
public class LocalizedRegularExpressionAttribute(string pattern) : ValidationAttribute
{
    private readonly Regex regex = new($"^(?:{pattern})$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    public string Pattern { get; } = pattern;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is LocalizedTextDto text && text.AllValues().Any(v => !string.IsNullOrWhiteSpace(v) && !regex.IsMatch(v)))
        {
            return new ValidationResult(
                ErrorMessage ?? $"Every language of {validationContext.DisplayName} must match {Pattern}.",
                validationContext.MemberName is { } member ? [member] : null);
        }
        return ValidationResult.Success;
    }
}
