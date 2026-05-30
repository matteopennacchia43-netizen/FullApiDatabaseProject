using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace FullApiDatabaseProject.Shared.Validation;

[AttributeUsage(AttributeTargets.Property)]
public sealed class DateAfterAttribute(string comparisonProperty) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        PropertyInfo? comparison = validationContext.ObjectType.GetProperty(comparisonProperty);
        if (comparison is null)
            return new ValidationResult($"Proprietà {comparisonProperty} non trovata.");

        if (value is DateTime date && comparison.GetValue(validationContext.ObjectInstance) is DateTime startDate)
        {
            if (date < startDate)
                return new ValidationResult(ErrorMessage ?? "La data di scadenza deve essere successiva alla data di emissione.");
        }

        return ValidationResult.Success;
    }
}
