using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public sealed class SummaryService(ExpenseDbContext dbContext) : ISummaryService
{
    public async Task<SummaryResponse> GetSummaryAsync(
        DateOnly? startDate,
        DateOnly? endDate,
        CancellationToken cancellationToken = default)
    {
        var transactions = dbContext.Transactions.AsNoTracking();

        if (startDate.HasValue)
        {
            transactions = transactions.Where(
                transaction => transaction.TransactionDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            transactions = transactions.Where(
                transaction => transaction.TransactionDate <= endDate.Value);
        }

        var totalsByType = await transactions
            .GroupBy(transaction => transaction.Category.Type)
            .Select(group => new
            {
                Type = group.Key,
                Total = group.Sum(transaction => transaction.Amount)
            })
            .ToListAsync(cancellationToken);

        var totalIncome = totalsByType
            .Where(total => total.Type == CategoryType.Income)
            .Select(total => total.Total)
            .SingleOrDefault();
        var totalExpenses = totalsByType
            .Where(total => total.Type == CategoryType.Expense)
            .Select(total => total.Total)
            .SingleOrDefault();

        return new SummaryResponse(
            totalIncome,
            totalExpenses,
            totalIncome - totalExpenses);
    }
}
