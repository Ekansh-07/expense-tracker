namespace ExpenseTracker.Application.DTOs.Analytics;

public class SummaryDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance { get; set; }
}

public class CategoryBreakdownDto
{
    public Guid CategoryId { get; set; }
    public required string CategoryName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }
}

public class MonthlyTrendDto
{
    public required string Month { get; set; } // Format: "YYYY-MM"
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
}

public class AnalyticsFilterDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
