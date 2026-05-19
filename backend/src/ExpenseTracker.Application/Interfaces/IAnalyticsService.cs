using ExpenseTracker.Application.DTOs.Analytics;

namespace ExpenseTracker.Application.Interfaces;

public interface IAnalyticsService
{
    Task<SummaryDto> GetSummaryAsync(Guid userId, AnalyticsFilterDto filter);
    Task<IEnumerable<CategoryBreakdownDto>> GetCategoryBreakdownAsync(Guid userId, AnalyticsFilterDto filter);
    Task<IEnumerable<MonthlyTrendDto>> GetMonthlyTrendAsync(Guid userId, AnalyticsFilterDto filter);
}
