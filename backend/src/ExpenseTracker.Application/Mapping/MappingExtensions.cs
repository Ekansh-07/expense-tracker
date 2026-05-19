using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Mapping;

public static class MappingExtensions
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            UserId = category.UserId,
            Name = category.Name,
            Color = category.Color,
            Icon = category.Icon,
            Type = category.Type
        };
    }

    public static TransactionDto ToDto(this Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            UserId = transaction.UserId,
            CategoryId = transaction.CategoryId,
            Amount = transaction.Amount,
            Type = transaction.Type,
            Date = transaction.Date,
            Note = transaction.Note,
            CreatedAt = transaction.CreatedAt,
            UpdatedAt = transaction.UpdatedAt,
            Category = transaction.Category?.ToDto()
        };
    }
}
