using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
