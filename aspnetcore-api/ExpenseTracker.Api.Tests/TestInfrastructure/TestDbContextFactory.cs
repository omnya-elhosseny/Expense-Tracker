using ExpenseTracker.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Tests.TestInfrastructure;

internal static class TestDbContextFactory
{
    public static ExpenseDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ExpenseDbContext>()
            .UseInMemoryDatabase($"expense-tracker-tests-{Guid.NewGuid()}")
            .Options;

        return new ExpenseDbContext(options);
    }
}
