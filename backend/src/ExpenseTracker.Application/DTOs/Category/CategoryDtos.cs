using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.DTOs.Category;

public class CategoryDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}

public class CreateCategoryDto
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}

public class UpdateCategoryDto
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required string Icon { get; set; }
    public TransactionType Type { get; set; }
}
