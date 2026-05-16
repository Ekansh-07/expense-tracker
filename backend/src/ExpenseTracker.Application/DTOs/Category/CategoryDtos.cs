using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.DTOs.Category;

public class CategoryDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}

public class CreateCategoryRequest
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}

public class UpdateCategoryRequest
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}
