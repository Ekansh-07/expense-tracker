using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Mapping;
using ExpenseTracker.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IValidator<CreateTransactionDto> _createValidator;
    private readonly IValidator<UpdateTransactionDto> _updateValidator;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
        ITransactionRepository repository,
        ICategoryRepository categoryRepository,
        IValidator<CreateTransactionDto> createValidator,
        IValidator<UpdateTransactionDto> updateValidator,
        ILogger<TransactionService> logger)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(Guid userId, TransactionFilterDto filterDto)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(userId, filterDto);
        var mappedItems = items.Select(t => t.ToDto());
        return new PagedResultDto<TransactionDto>(mappedItems, totalCount, filterDto.Page, filterDto.PageSize);
    }

    public async Task<TransactionDto> GetTransactionByIdAsync(Guid userId, Guid id)
    {
        var transaction = await _repository.GetByIdAsync(id, userId);
        if (transaction == null)
        {
            throw new NotFoundException("Transaction not found.");
        }

        return transaction.ToDto();
    }

    public async Task<TransactionDto> CreateTransactionAsync(Guid userId, CreateTransactionDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, userId);
        if (category == null)
        {
            throw new BadRequestException("Category not found or access denied.");
        }

        if (category.Type != dto.Type)
        {
            throw new BadRequestException($"Transaction type '{dto.Type}' must match category type '{category.Type}'.");
        }

        var transaction = new Transaction
        {
            UserId = userId,
            CategoryId = dto.CategoryId,
            Amount = dto.Amount,
            Type = dto.Type,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(transaction);
        created.Category = category; // Pre-populate to map correctly
        _logger.LogInformation("User {UserId} created transaction {TransactionId} of type {TransactionType} under category {CategoryId}.", userId, created.Id, dto.Type, dto.CategoryId);

        return created.ToDto();
    }

    public async Task<TransactionDto> UpdateTransactionAsync(Guid userId, Guid id, UpdateTransactionDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var transaction = await _repository.GetByIdAsync(id, userId);
        if (transaction == null)
        {
            throw new NotFoundException("Transaction not found.");
        }

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, userId);
        if (category == null)
        {
            throw new BadRequestException("Category not found or access denied.");
        }

        if (category.Type != dto.Type)
        {
            throw new BadRequestException($"Transaction type '{dto.Type}' must match category type '{category.Type}'.");
        }

        transaction.CategoryId = dto.CategoryId;
        transaction.Amount = dto.Amount;
        transaction.Type = dto.Type;
        transaction.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        transaction.Note = dto.Note;
        transaction.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(transaction);
        transaction.Category = category; // Pre-populate to map correctly
        _logger.LogInformation("User {UserId} updated transaction {TransactionId}.", userId, id);

        return transaction.ToDto();
    }

    public async Task DeleteTransactionAsync(Guid userId, Guid id)
    {
        var transaction = await _repository.GetByIdAsync(id, userId);
        if (transaction == null)
        {
            throw new NotFoundException("Transaction not found.");
        }

        await _repository.DeleteAsync(transaction);
        _logger.LogInformation("User {UserId} soft-deleted transaction {TransactionId}.", userId, id);
    }
}
