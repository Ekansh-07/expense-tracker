using ExpenseTracker.Application.DTOs.Transaction;

namespace ExpenseTracker.Application.Interfaces;

public interface ITransactionService
{
    Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(Guid userId, TransactionFilterDto filterDto);
    Task<TransactionDto> GetTransactionByIdAsync(Guid userId, Guid id);
    Task<TransactionDto> CreateTransactionAsync(Guid userId, CreateTransactionDto dto);
    Task<TransactionDto> UpdateTransactionAsync(Guid userId, Guid id, UpdateTransactionDto dto);
    Task DeleteTransactionAsync(Guid userId, Guid id);
}
