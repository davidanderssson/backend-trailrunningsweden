using System.ComponentModel.DataAnnotations;
using TRS_Lib.Dtos;

namespace TRS_Lib.Validation;

// Max length for every language of a LocalizedTextDto
[AttributeUsage(AttributeTargets.Property)]
public class LocalizedMaxLengthAttribute(int length) : ValidationAttribute
{
    public int Length { get; } = length;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is LocalizedTextDto text && text.AllValues().Any(v => v is not null && v.Length > Length))
        {
            return new ValidationResult(
                $"Every language of {validationContext.DisplayName} must be at most {Length} characters.",
                validationContext.MemberName is { } member ? [member] : null);
        }
        return ValidationResult.Success;
    }
}
