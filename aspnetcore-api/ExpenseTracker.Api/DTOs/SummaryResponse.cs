using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.DTOs;

public sealed record SummaryResponse(
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance);

public sealed class SummaryQueryParameters : IValidatableObject
{
    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && StartDate > EndDate)
        {
            yield return new ValidationResult(
                "Start date must not be later than end date.",
                new[] { nameof(StartDate), nameof(EndDate) });
        }
    }
}
