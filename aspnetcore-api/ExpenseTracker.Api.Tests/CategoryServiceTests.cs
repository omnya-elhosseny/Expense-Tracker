using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Services;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class CategoryServiceTests
{
    [Fact]
    public async Task CreateGetUpdateAndDeleteCategory_Succeeds()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new CategoryService(dbContext);

        var created = await service.CreateAsync("  Salary  ", CategoryType.Income);
        var fetched = await service.GetByIdAsync(created.Id);
        Assert.Equal("Salary", created.Name);
        Assert.Equal("Salary", fetched.Name);

        var updated = await service.UpdateAsync(created.Id, "  Paycheck ", CategoryType.Income);
        await service.DeleteAsync(created.Id);

        Assert.Equal("Paycheck", updated.Name);
        Assert.Empty(dbContext.Categories);
    }

    [Fact]
    public async Task CreateDuplicateNameAndType_ThrowsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new CategoryService(dbContext);
        await service.CreateAsync("Food", CategoryType.Expense);

        await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.CreateAsync(" Food ", CategoryType.Expense));
    }

    [Fact]
    public async Task DeleteReferencedCategory_ThrowsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var category = new Category { Name = "Food", Type = CategoryType.Expense };
        dbContext.Categories.Add(category);
        dbContext.Transactions.Add(new Transaction
        {
            Category = category,
            Title = "Lunch",
            Amount = 12m,
            TransactionDate = new DateOnly(2026, 1, 5)
        });
        await dbContext.SaveChangesAsync();
        var service = new CategoryService(dbContext);

        await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.DeleteAsync(category.Id));
    }

    [Fact]
    public async Task ChangeTypeOfReferencedCategory_ThrowsConflict()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var category = new Category { Name = "Food", Type = CategoryType.Expense };
        dbContext.Categories.Add(category);
        dbContext.Transactions.Add(new Transaction
        {
            Category = category,
            Title = "Lunch",
            Amount = 12m,
            TransactionDate = new DateOnly(2026, 1, 5)
        });
        await dbContext.SaveChangesAsync();
        var service = new CategoryService(dbContext);

        await Assert.ThrowsAsync<ResourceConflictException>(
            () => service.UpdateAsync(category.Id, "Food", CategoryType.Income));
    }

    [Fact]
    public async Task UpdateTypeOfUnreferencedCategory_Succeeds()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new CategoryService(dbContext);
        var category = await service.CreateAsync("Adjustment", CategoryType.Expense);

        var updated = await service.UpdateAsync(category.Id, "Adjustment", CategoryType.Income);

        Assert.Equal(CategoryType.Income, updated.Type);
    }
}
