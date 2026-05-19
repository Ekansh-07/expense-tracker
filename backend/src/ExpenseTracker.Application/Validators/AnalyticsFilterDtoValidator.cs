using ExpenseTracker.Application.DTOs.Analytics;
using FluentValidation;

namespace ExpenseTracker.Application.Validators;

public class AnalyticsFilterDtoValidator : AbstractValidator<AnalyticsFilterDto>
{
    public AnalyticsFilterDtoValidator()
    {
        RuleFor(x => x.StartDate)
            .Must(d => !d.HasValue || d.Value.Kind == DateTimeKind.Utc)
            .WithMessage("Start date must be in UTC.");

        RuleFor(x => x.EndDate)
            .Must(d => !d.HasValue || d.Value.Kind == DateTimeKind.Utc)
            .WithMessage("End date must be in UTC.");

        RuleFor(x => x)
            .Must(x => !x.StartDate.HasValue || !x.EndDate.HasValue || x.StartDate.Value <= x.EndDate.Value)
            .WithMessage("Start date must be less than or equal to end date.");
    }
}
