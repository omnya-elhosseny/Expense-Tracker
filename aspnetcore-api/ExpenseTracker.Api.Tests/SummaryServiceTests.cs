using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Services;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class SummaryServiceTests
{
    [Fact]
    public async Task GetSummary_SumsByCategoryTypeAndComputesBalance()
    {
        await using var dbContext = TestDbContextFactory.Create();
        AddTransaction(dbContext, CategoryType.Income, 100m, new DateOnly(2026, 1, 5));
        AddTransaction(dbContext, CategoryType.Income, 50m, new DateOnly(2026, 1, 6));
        AddTransaction(dbContext, CategoryType.Expense, 30m, new DateOnly(2026, 1, 7));
        await dbContext.SaveChangesAsync();
        var service = new SummaryService(dbContext);

        var summary = await service.GetSummaryAsync(null, null);

        Assert.Equal(150m, summary.TotalIncome);
        Assert.Equal(30m, summary.TotalExpenses);
        Assert.Equal(120m, summary.Balance);
    }

    [Fact]
    public async Task GetSummary_AppliesInclusiveDateRange()
    {
        await using var dbContext = TestDbContextFactory.Create();
        AddTransaction(dbContext, CategoryType.Income, 10m, new DateOnly(2026, 1, 4));
        AddTransaction(dbContext, CategoryType.Income, 20m, new DateOnly(2026, 1, 5));
        AddTransaction(dbContext, CategoryType.Expense, 5m, new DateOnly(2026, 1, 6));
        AddTransaction(dbContext, CategoryType.Expense, 50m, new DateOnly(2026, 1, 7));
        await dbContext.SaveChangesAsync();
        var service = new SummaryService(dbContext);

        var summary = await service.GetSummaryAsync(
            new DateOnly(2026, 1, 5),
            new DateOnly(2026, 1, 6));

        Assert.Equal(20m, summary.TotalIncome);
        Assert.Equal(5m, summary.TotalExpenses);
        Assert.Equal(15m, summary.Balance);
    }

    [Fact]
    public async Task GetSummary_WithNoMatchingTransactions_ReturnsZeroTotals()
    {
        await using var dbContext = TestDbContextFactory.Create();
        AddTransaction(dbContext, CategoryType.Income, 10m, new DateOnly(2026, 1, 5));
        await dbContext.SaveChangesAsync();
        var service = new SummaryService(dbContext);

        var summary = await service.GetSummaryAsync(
            new DateOnly(2026, 2, 1),
            new DateOnly(2026, 2, 28));

        Assert.Equal(0m, summary.TotalIncome);
        Assert.Equal(0m, summary.TotalExpenses);
        Assert.Equal(0m, summary.Balance);
    }

    private static void AddTransaction(
        ExpenseTracker.Api.Data.ExpenseDbContext dbContext,
        CategoryType categoryType,
        decimal amount,
        DateOnly date)
    {
        var category = new Category
        {
            Name = $"{categoryType}-{Guid.NewGuid()}",
            Type = categoryType
        };
        dbContext.Transactions.Add(new Transaction
        {
            Category = category,
            Title = "Test transaction",
            Amount = amount,
            TransactionDate = date
        });
    }
}
