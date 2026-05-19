using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Application.Validators;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ExpenseTracker.Application.Tests;

public class TransactionServiceTests
{
    private readonly Mock<ITransactionRepository> _transactionRepoMock;
    private readonly Mock<ICategoryRepository> _categoryRepoMock;
    private readonly Mock<ILogger<TransactionService>> _loggerMock;
    private readonly CreateTransactionDtoValidator _createValidator;
    private readonly UpdateTransactionDtoValidator _updateValidator;
    private readonly TransactionService _service;

    public TransactionServiceTests()
    {
        _transactionRepoMock = new Mock<ITransactionRepository>();
        _categoryRepoMock = new Mock<ICategoryRepository>();
        _loggerMock = new Mock<ILogger<TransactionService>>();
        _createValidator = new CreateTransactionDtoValidator();
        _updateValidator = new UpdateTransactionDtoValidator();

        _service = new TransactionService(
            _transactionRepoMock.Object,
            _categoryRepoMock.Object,
            _createValidator,
            _updateValidator,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task CreateTransactionAsync_WithMatchingTypes_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var utcNow = DateTime.UtcNow;

        var category = new Category
        {
            Id = categoryId,
            UserId = userId,
            Name = "Food & Dining",
            Color = "#FF9500",
            Icon = "food",
            Type = TransactionType.Expense
        };

        var dto = new CreateTransactionDto
        {
            CategoryId = categoryId,
            Amount = 100.50m,
            Type = TransactionType.Expense,
            Date = utcNow,
            Note = "Lunch at cafe"
        };

        _categoryRepoMock.Setup(repo => repo.GetByIdAsync(categoryId, userId))
            .ReturnsAsync(category);

        _transactionRepoMock.Setup(repo => repo.CreateAsync(It.IsAny<Transaction>()))
            .ReturnsAsync((Transaction t) => t);

        // Act
        var result = await _service.CreateTransactionAsync(userId, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Amount, result.Amount);
        Assert.Equal(dto.Type, result.Type);
        Assert.Equal(dto.Note, result.Note);
        Assert.Equal(dto.Date, result.Date);
        _transactionRepoMock.Verify(repo => repo.CreateAsync(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public async Task CreateTransactionAsync_WithTypeMismatch_ShouldThrowBadRequestException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var utcNow = DateTime.UtcNow;

        var category = new Category
        {
            Id = categoryId,
            UserId = userId,
            Name = "Freelance",
            Color = "#FFCC00",
            Icon = "briefcase",
            Type = TransactionType.Income // Category is Income
        };

        var dto = new CreateTransactionDto
        {
            CategoryId = categoryId,
            Amount = 50.00m,
            Type = TransactionType.Expense, // Transaction is Expense
            Date = utcNow,
            Note = "Type mismatch test"
        };

        _categoryRepoMock.Setup(repo => repo.GetByIdAsync(categoryId, userId))
            .ReturnsAsync(category);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CreateTransactionAsync(userId, dto));

        Assert.Contains("must match category type", exception.Message);
        _transactionRepoMock.Verify(repo => repo.CreateAsync(It.IsAny<Transaction>()), Times.Never);
    }

    [Fact]
    public async Task CreateTransactionAsync_WithNonUtcDate_ShouldThrowBadRequestException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var localNow = DateTime.Now; // local DateTime instead of UTC

        var dto = new CreateTransactionDto
        {
            CategoryId = categoryId,
            Amount = 25.00m,
            Type = TransactionType.Expense,
            Date = localNow,
            Note = "Non-UTC date test"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CreateTransactionAsync(userId, dto));

        Assert.Contains("must be in UTC", exception.Message);
        _transactionRepoMock.Verify(repo => repo.CreateAsync(It.IsAny<Transaction>()), Times.Never);
    }

    [Fact]
    public async Task DeleteTransactionAsync_ShouldSoftDelete()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var transactionId = Guid.NewGuid();
        var transaction = new Transaction
        {
            Id = transactionId,
            UserId = userId,
            CategoryId = Guid.NewGuid(),
            Amount = 10.00m,
            Type = TransactionType.Expense,
            Date = DateTime.UtcNow
        };

        _transactionRepoMock.Setup(repo => repo.GetByIdAsync(transactionId, userId))
            .ReturnsAsync(transaction);

        _transactionRepoMock.Setup(repo => repo.DeleteAsync(transaction))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteTransactionAsync(userId, transactionId);

        // Assert
        _transactionRepoMock.Verify(repo => repo.DeleteAsync(transaction), Times.Once);
    }
}
