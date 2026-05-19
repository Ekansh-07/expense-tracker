using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Transaction> Items, int TotalCount)> GetPagedAsync(Guid userId, TransactionFilterDto filters)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        if (filters.StartDate.HasValue)
        {
            query = query.Where(t => t.Date >= DateTime.SpecifyKind(filters.StartDate.Value, DateTimeKind.Utc));
        }

        if (filters.EndDate.HasValue)
        {
            query = query.Where(t => t.Date <= DateTime.SpecifyKind(filters.EndDate.Value, DateTimeKind.Utc));
        }

        if (filters.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filters.CategoryId.Value);
        }

        if (filters.Type.HasValue)
        {
            query = query.Where(t => t.Type == filters.Type.Value);
        }

        // Order by Date descending to show recent first, then by CreatedAt descending
        query = query.OrderByDescending(t => t.Date)
                     .ThenByDescending(t => t.CreatedAt);

        var totalCount = await query.CountAsync();

        var page = filters.Page > 0 ? filters.Page : 1;
        var pageSize = filters.PageSize > 0 ? filters.PageSize : 10;

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        _context.Entry(transaction).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Transaction transaction)
    {
        // Soft delete implementation
        transaction.IsDeleted = true;
        transaction.UpdatedAt = DateTime.UtcNow;
        _context.Entry(transaction).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}
