using ExpenseTracker.Api.Entities;

namespace ExpenseTracker.Api.Services;

public interface ITransactionService
{
    Task<Transaction> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Transaction> CreateAsync(
        int categoryId,
        string title,
        string? description,
        decimal amount,
        DateOnly transactionDate,
        CancellationToken cancellationToken = default);

    Task<Transaction> UpdateAsync(
        int id,
        string title,
        string? description,
        decimal amount,
        DateOnly transactionDate,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
