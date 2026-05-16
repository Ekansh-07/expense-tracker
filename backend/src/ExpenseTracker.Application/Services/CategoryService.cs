using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync(Guid userId)
    {
        var categories = await _repository.GetAllByUserIdAsync(userId);
        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Color = c.Color,
            Icon = c.Icon,
            Type = c.Type
        });
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(Guid id, Guid userId)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            Icon = category.Icon,
            Type = category.Type
        };
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, Guid userId)
    {
        var category = new Category
        {
            UserId = userId,
            Name = request.Name,
            Color = request.Color,
            Icon = request.Icon,
            Type = request.Type
        };

        var created = await _repository.AddAsync(category);

        return new CategoryDto
        {
            Id = created.Id,
            Name = created.Name,
            Color = created.Color,
            Icon = created.Icon,
            Type = created.Type
        };
    }

    public async Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, Guid userId)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return false;

        category.Name = request.Name;
        category.Color = request.Color;
        category.Icon = request.Icon;
        category.Type = request.Type;

        await _repository.UpdateAsync(category);
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(Guid id, Guid userId)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null || category.UserId != userId) return false;

        await _repository.DeleteAsync(category);
        return true;
    }
}
