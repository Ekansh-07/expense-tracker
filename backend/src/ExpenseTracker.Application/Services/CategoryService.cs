using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Mapping;
using ExpenseTracker.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IValidator<CreateCategoryDto> _createValidator;
    private readonly IValidator<UpdateCategoryDto> _updateValidator;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository repository,
        IValidator<CreateCategoryDto> createValidator,
        IValidator<UpdateCategoryDto> updateValidator,
        ILogger<CategoryService> logger)
    {
        _repository = repository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync(Guid userId)
    {
        var categories = await _repository.GetAllAsync(userId);
        return categories.Select(c => c.ToDto());
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(Guid userId, Guid id)
    {
        var category = await _repository.GetByIdAsync(id, userId);
        return category?.ToDto();
    }

    public async Task<CategoryDto> CreateCategoryAsync(Guid userId, CreateCategoryDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var normalizedName = dto.Name.Trim();

        var existing = await _repository.GetAllAsync(userId);
        if (existing.Any(c => c.Name.Trim().Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new BadRequestException($"A category named '{normalizedName}' already exists.");
        }

        var category = new Category
        {
            UserId = userId,
            Name = normalizedName,
            Color = dto.Color,
            Icon = dto.Icon,
            Type = dto.Type
        };

        var created = await _repository.CreateAsync(category);
        _logger.LogInformation("User {UserId} created category {CategoryId} ('{CategoryName}').", userId, created.Id, normalizedName);

        return created.ToDto();
    }

    public async Task<CategoryDto> UpdateCategoryAsync(Guid userId, Guid id, UpdateCategoryDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var category = await _repository.GetByIdAsync(id, userId);
        if (category == null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (category.UserId == null)
        {
            throw new BadRequestException("System categories are read-only.");
        }

        var normalizedName = dto.Name.Trim();

        var existing = await _repository.GetAllAsync(userId);
        if (existing.Any(c => c.Id != id && c.Name.Trim().Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new BadRequestException($"A category named '{normalizedName}' already exists.");
        }

        category.Name = normalizedName;
        category.Color = dto.Color;
        category.Icon = dto.Icon;
        category.Type = dto.Type;

        await _repository.UpdateAsync(category);
        _logger.LogInformation("User {UserId} updated category {CategoryId}.", userId, id);

        return category.ToDto();
    }

    public async Task DeleteCategoryAsync(Guid userId, Guid id)
    {
        var category = await _repository.GetByIdAsync(id, userId);
        if (category == null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (category.UserId == null)
        {
            throw new BadRequestException("System categories cannot be deleted.");
        }

        var hasTransactions = await _repository.HasTransactionsAsync(id);
        if (hasTransactions)
        {
            throw new BadRequestException("Cannot delete category because it has associated transactions.");
        }

        await _repository.DeleteAsync(category);
        _logger.LogInformation("User {UserId} deleted category {CategoryId}.", userId, id);
    }
}
