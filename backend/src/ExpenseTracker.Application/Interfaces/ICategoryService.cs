using ExpenseTracker.Application.DTOs.Category;

namespace ExpenseTracker.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync(Guid userId);
    Task<CategoryDto?> GetCategoryByIdAsync(Guid userId, Guid id);
    Task<CategoryDto> CreateCategoryAsync(Guid userId, CreateCategoryDto dto);
    Task<CategoryDto> UpdateCategoryAsync(Guid userId, Guid id, UpdateCategoryDto dto);
    Task DeleteCategoryAsync(Guid userId, Guid id);
}
