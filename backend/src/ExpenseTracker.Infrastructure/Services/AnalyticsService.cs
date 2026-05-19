using ExpenseTracker.Application.DTOs.Analytics;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ApplicationDbContext _context;

    public AnalyticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SummaryDto> GetSummaryAsync(Guid userId, AnalyticsFilterDto filter)
    {
        var end = DateTime.SpecifyKind(filter.EndDate ?? DateTime.UtcNow, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind(filter.StartDate ?? end.AddDays(-30), DateTimeKind.Utc);

        var query = _context.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.Date >= start && t.Date <= end);

        var summary = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalIncome = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
                TotalExpense = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount)
            })
            .FirstOrDefaultAsync();

        if (summary == null)
        {
            return new SummaryDto
            {
                TotalIncome = 0m,
                TotalExpense = 0m,
                Balance = 0m
            };
        }

        return new SummaryDto
        {
            TotalIncome = summary.TotalIncome,
            TotalExpense = summary.TotalExpense,
            Balance = summary.TotalIncome - summary.TotalExpense
        };
    }

    public async Task<IEnumerable<CategoryBreakdownDto>> GetCategoryBreakdownAsync(Guid userId, AnalyticsFilterDto filter)
    {
        var end = DateTime.SpecifyKind(filter.EndDate ?? DateTime.UtcNow, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind(filter.StartDate ?? end.AddDays(-30), DateTimeKind.Utc);

        var query = _context.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.Date >= start && t.Date <= end);

        var total = await query.SumAsync(t => t.Amount);

        var breakdowns = await query
            .GroupBy(t => new { t.CategoryId, CategoryName = t.Category!.Name })
            .Select(g => new
            {
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.CategoryName,
                TotalAmount = g.Sum(t => t.Amount)
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToListAsync();

        return breakdowns.Select(b => new CategoryBreakdownDto
        {
            CategoryId = b.CategoryId,
            CategoryName = b.CategoryName,
            TotalAmount = b.TotalAmount,
            Percentage = total == 0 ? 0m : Math.Round((b.TotalAmount / total) * 100, 2)
        }).ToList();
    }

    public async Task<IEnumerable<MonthlyTrendDto>> GetMonthlyTrendAsync(Guid userId, AnalyticsFilterDto filter)
    {
        var end = DateTime.SpecifyKind(filter.EndDate ?? DateTime.UtcNow, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind(filter.StartDate ?? end.AddDays(-30), DateTimeKind.Utc);

        var query = _context.Transactions
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.Date >= start && t.Date <= end);

        var trends = await query
            .GroupBy(t => new { Year = t.Date.Year, Month = t.Date.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalIncome = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
                TotalExpense = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        return trends.Select(t => new MonthlyTrendDto
        {
            Month = $"{t.Year}-{t.Month:D2}",
            TotalIncome = t.TotalIncome,
            TotalExpense = t.TotalExpense
        }).ToList();
    }
}
