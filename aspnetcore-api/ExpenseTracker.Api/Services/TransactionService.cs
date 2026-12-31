using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ExpenseTracker.Api.Services;

public sealed class TransactionService(ExpenseDbContext dbContext) : ITransactionService
{
    private const string CategoryForeignKeyConstraint = "fk_transactions_category";

    public async Task<Transaction> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Transactions
            .AsNoTracking()
            .Include(transaction => transaction.Category)
            .SingleOrDefaultAsync(transaction => transaction.Id == id, cancellationToken)
            ?? throw TransactionNotFound(id);
    }

    public async Task<Transaction> CreateAsync(
        int categoryId,
        string title,
        string? description,
        decimal amount,
        DateOnly transactionDate,
        CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories
            .SingleOrDefaultAsync(item => item.Id == categoryId, cancellationToken)
            ?? throw CategoryNotFound(categoryId);

        var transaction = new Transaction
        {
            CategoryId = category.Id,
            Category = category,
            Title = title.Trim(),
            Description = description?.Trim(),
            Amount = amount,
            TransactionDate = transactionDate
        };

        dbContext.Transactions.Add(transaction);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsCategoryForeignKeyViolation(exception))
        {
            throw CategoryNotFound(categoryId);
        }

        return transaction;
    }

    public async Task<Transaction> UpdateAsync(
        int id,
        string title,
        string? description,
        decimal amount,
        DateOnly transactionDate,
        CancellationToken cancellationToken = default)
    {
        var transaction = await dbContext.Transactions
            .Include(item => item.Category)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw TransactionNotFound(id);

        transaction.Title = title.Trim();
        transaction.Description = description?.Trim();
        transaction.Amount = amount;
        transaction.TransactionDate = transactionDate;

        await dbContext.SaveChangesAsync(cancellationToken);
        return transaction;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await dbContext.Transactions
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw TransactionNotFound(id);

        dbContext.Transactions.Remove(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static ResourceNotFoundException TransactionNotFound(int id)
    {
        return new ResourceNotFoundException($"Transaction with id {id} was not found.");
    }

    private static ResourceNotFoundException CategoryNotFound(int id)
    {
        return new ResourceNotFoundException($"Category with id {id} was not found.");
    }

    private static bool IsCategoryForeignKeyViolation(DbUpdateException exception)
    {
        return exception.GetBaseException() is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation
            && postgresException.ConstraintName == CategoryForeignKeyConstraint;
    }
}
