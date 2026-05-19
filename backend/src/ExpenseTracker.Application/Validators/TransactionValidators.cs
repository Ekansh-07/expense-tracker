using ExpenseTracker.Application.DTOs.Transaction;
using FluentValidation;

namespace ExpenseTracker.Application.Validators;

public class CreateTransactionDtoValidator : AbstractValidator<CreateTransactionDto>
{
    public CreateTransactionDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid transaction type.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Transaction date is required.")
            .LessThanOrEqualTo(x => DateTime.UtcNow.AddMinutes(1)).WithMessage("Transaction date cannot be in the future.");

        RuleFor(x => x.Date.Kind)
            .Equal(DateTimeKind.Utc).WithMessage("Transaction date must be in UTC.");
    }
}

public class UpdateTransactionDtoValidator : AbstractValidator<UpdateTransactionDto>
{
    public UpdateTransactionDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid transaction type.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Transaction date is required.")
            .LessThanOrEqualTo(x => DateTime.UtcNow.AddMinutes(1)).WithMessage("Transaction date cannot be in the future.");

        RuleFor(x => x.Date.Kind)
            .Equal(DateTimeKind.Utc).WithMessage("Transaction date must be in UTC.");
    }
}
