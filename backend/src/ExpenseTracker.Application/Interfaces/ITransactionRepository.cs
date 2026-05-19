using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces;

public interface ITransactionRepository
{
    Task<(IEnumerable<Transaction> Items, int TotalCount)> GetPagedAsync(Guid userId, TransactionFilterDto filters);
    Task<Transaction?> GetByIdAsync(Guid id, Guid userId);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(Transaction transaction);
}
