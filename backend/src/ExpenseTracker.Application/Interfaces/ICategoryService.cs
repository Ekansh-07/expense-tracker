using ExpenseTracker.Application.DTOs.Category;

namespace ExpenseTracker.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync(Guid userId);
    Task<CategoryDto?> GetCategoryByIdAsync(Guid id, Guid userId);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, Guid userId);
    Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, Guid userId);
    Task<bool> DeleteCategoryAsync(Guid id, Guid userId);
}
