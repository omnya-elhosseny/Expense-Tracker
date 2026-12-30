using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public sealed class InitialCategorySeeder(
    ExpenseDbContext dbContext,
    ILogger<InitialCategorySeeder> logger) : IInitialCategorySeeder
{
    private const string SeedKey = "predefined-categories-v1";
    private const long AdvisoryLockKey = 614728193;

    private static readonly (string Name, CategoryType Type)[] InitialCategories =
    [
        ("Salary", CategoryType.Income),
        ("Freelance", CategoryType.Income),
        ("Investment", CategoryType.Income),
        ("Other Income", CategoryType.Income),
        ("Food", CategoryType.Expense),
        ("Transportation", CategoryType.Expense),
        ("Bills", CategoryType.Expense),
        ("Shopping", CategoryType.Expense),
        ("Healthcare", CategoryType.Expense),
        ("Entertainment", CategoryType.Expense),
        ("Other Expense", CategoryType.Expense)
    ];

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        await dbContext.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock({0})",
            new object[] { AdvisoryLockKey },
            cancellationToken);

        var alreadySeeded = await dbContext.SeedHistory
            .AnyAsync(seed => seed.SeedKey == SeedKey, cancellationToken);

        if (alreadySeeded)
        {
            logger.LogInformation("Initial category seeding was already completed.");
            await transaction.CommitAsync(cancellationToken);
            return;
        }

        var existingCategories = await dbContext.Categories
            .Select(category => new { category.Name, category.Type })
            .ToListAsync(cancellationToken);
        var existingPairs = existingCategories
            .Select(category => (category.Name, category.Type))
            .ToHashSet();

        var missingCategories = InitialCategories
            .Where(category => !existingPairs.Contains(category))
            .Select(category => new Category
            {
                Name = category.Name,
                Type = category.Type
            })
            .ToArray();

        dbContext.Categories.AddRange(missingCategories);
        dbContext.SeedHistory.Add(new SeedHistory { SeedKey = SeedKey });
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation(
            "Initial category seeding completed; added {CategoryCount} categories.",
            missingCategories.Length);
    }
}
