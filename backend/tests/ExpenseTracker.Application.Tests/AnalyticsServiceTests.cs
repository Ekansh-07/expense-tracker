using ExpenseTracker.Application.DTOs.Analytics;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExpenseTracker.Application.Tests;

public class AnalyticsServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetSummaryAsync_ShouldCalculateCorrectTotalsAndFilterByUserAndDate()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

        var category = new Category
        {
            Id = Guid.NewGuid(),
            UserId = userId1,
            Name = "Food",
            Color = "Blue",
            Icon = "food",
            Type = TransactionType.Expense
        };
        context.Categories.Add(category);

        var utcNow = DateTime.UtcNow;
        var start = utcNow.AddDays(-10);
        var end = utcNow;

        // Transactions within date range for User 1
        context.Transactions.AddRange(
            new Transaction { Id = Guid.NewGuid(), UserId = userId1, CategoryId = category.Id, Amount = 150.00m, Type = TransactionType.Income, Date = utcNow.AddDays(-5) },
            new Transaction { Id = Guid.NewGuid(), UserId = userId1, CategoryId = category.Id, Amount = 50.00m, Type = TransactionType.Expense, Date = utcNow.AddDays(-2) }
        );

        // Transaction outside date range for User 1
        context.Transactions.Add(
            new Transaction { Id = Guid.NewGuid(), UserId = userId1, CategoryId = category.Id, Amount = 1000.00m, Type = TransactionType.Income, Date = utcNow.AddDays(-40) }
        );

        // Transaction for User 2
        context.Transactions.Add(
            new Transaction { Id = Guid.NewGuid(), UserId = userId2, CategoryId = category.Id, Amount = 999.00m, Type = TransactionType.Income, Date = utcNow.AddDays(-5) }
        );

        await context.SaveChangesAsync();

        var service = new AnalyticsService(context);
        var filter = new AnalyticsFilterDto { StartDate = start, EndDate = end };

        // Act
        var result = await service.GetSummaryAsync(userId1, filter);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(150.00m, result.TotalIncome);
        Assert.Equal(50.00m, result.TotalExpense);
        Assert.Equal(100.00m, result.Balance);
    }

    [Fact]
    public async Task GetSummaryAsync_ZeroState_ShouldReturnZeroes()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var service = new AnalyticsService(context);
        var filter = new AnalyticsFilterDto();

        // Act
        var result = await service.GetSummaryAsync(userId, filter);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpense);
        Assert.Equal(0m, result.Balance);
    }

    [Fact]
    public async Task GetCategoryBreakdownAsync_ShouldCalculatePercentagesAndSortDescending()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var userId = Guid.NewGuid();

        var cat1 = new Category { Id = Guid.NewGuid(), UserId = userId, Name = "Food", Color = "Red", Icon = "food", Type = TransactionType.Expense };
        var cat2 = new Category { Id = Guid.NewGuid(), UserId = userId, Name = "Rent", Color = "Blue", Icon = "home", Type = TransactionType.Expense };
        context.Categories.AddRange(cat1, cat2);

        var utcNow = DateTime.UtcNow;
        var start = utcNow.AddDays(-10);
        var end = utcNow;

        // Total amount = 50 + 150 = 200
        context.Transactions.AddRange(
            new Transaction { Id = Guid.NewGuid(), UserId = userId, CategoryId = cat1.Id, Amount = 50.00m, Type = TransactionType.Expense, Date = utcNow.AddDays(-2) },
            new Transaction { Id = Guid.NewGuid(), UserId = userId, CategoryId = cat2.Id, Amount = 150.00m, Type = TransactionType.Expense, Date = utcNow.AddDays(-5) }
        );

        await context.SaveChangesAsync();

        var service = new AnalyticsService(context);
        var filter = new AnalyticsFilterDto { StartDate = start, EndDate = end };

        // Act
        var result = (await service.GetCategoryBreakdownAsync(userId, filter)).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        
        // Assert descending order (cat2 total is 150, cat1 is 50)
        Assert.Equal(cat2.Id, result[0].CategoryId);
        Assert.Equal("Rent", result[0].CategoryName);
        Assert.Equal(150.00m, result[0].TotalAmount);
        Assert.Equal(75.00m, result[0].Percentage); // 150 / 200 * 100 = 75%

        Assert.Equal(cat1.Id, result[1].CategoryId);
        Assert.Equal("Food", result[1].CategoryName);
        Assert.Equal(50.00m, result[1].TotalAmount);
        Assert.Equal(25.00m, result[1].Percentage); // 50 / 200 * 100 = 25%
    }

    [Fact]
    public async Task GetMonthlyTrendAsync_ShouldGroupAndSortCorrectly()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var userId = Guid.NewGuid();

        var cat = new Category { Id = Guid.NewGuid(), UserId = userId, Name = "Misc", Color = "Gray", Icon = "misc", Type = TransactionType.Expense };
        context.Categories.Add(cat);

        // Transactions spread across months
        context.Transactions.AddRange(
            new Transaction { Id = Guid.NewGuid(), UserId = userId, CategoryId = cat.Id, Amount = 100.00m, Type = TransactionType.Income, Date = new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = Guid.NewGuid(), UserId = userId, CategoryId = cat.Id, Amount = 40.00m, Type = TransactionType.Expense, Date = new DateTime(2026, 2, 20, 0, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = Guid.NewGuid(), UserId = userId, CategoryId = cat.Id, Amount = 200.00m, Type = TransactionType.Income, Date = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc) }
        );

        await context.SaveChangesAsync();

        var service = new AnalyticsService(context);
        var filter = new AnalyticsFilterDto
        {
            StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 2, 28, 23, 59, 59, DateTimeKind.Utc)
        };

        // Act
        var result = (await service.GetMonthlyTrendAsync(userId, filter)).ToList();

        // Assert
        Assert.Equal(2, result.Count);

        // Sorted ascending: 2026-01 then 2026-02
        Assert.Equal("2026-01", result[0].Month);
        Assert.Equal(200.00m, result[0].TotalIncome);
        Assert.Equal(0m, result[0].TotalExpense);

        Assert.Equal("2026-02", result[1].Month);
        Assert.Equal(100.00m, result[1].TotalIncome);
        Assert.Equal(40.00m, result[1].TotalExpense);
    }
}
