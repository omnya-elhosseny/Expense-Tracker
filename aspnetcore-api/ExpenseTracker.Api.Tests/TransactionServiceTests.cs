using System.ComponentModel.DataAnnotations;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Services;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class TransactionServiceTests
{
    [Fact]
    public async Task CreateGetUpdateAndDeleteTransaction_Succeeds()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var category = new Category { Name = "Food", Type = CategoryType.Expense };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
        var service = new TransactionService(dbContext);
        var initialDate = new DateOnly(2026, 1, 5);
        var updatedDate = new DateOnly(2026, 1, 6);

        var created = await service.CreateAsync(
            category.Id,
            "  Lunch  ",
            "  Team meal  ",
            15m,
            initialDate);
        var fetched = await service.GetByIdAsync(created.Id);
        Assert.Equal(category.Id, created.CategoryId);
        Assert.Equal("Lunch", created.Title);
        Assert.Equal("Team meal", created.Description);
        Assert.Equal(category.Id, fetched.CategoryId);

        var updated = await service.UpdateAsync(
            created.Id,
            "  Dinner ",
            null,
            20m,
            updatedDate);
        await service.DeleteAsync(created.Id);

        Assert.Equal("Dinner", updated.Title);
        Assert.Null(updated.Description);
        Assert.Equal(20m, updated.Amount);
        Assert.Equal(updatedDate, updated.TransactionDate);
        Assert.Empty(dbContext.Transactions);
    }

    [Fact]
    public async Task CreateWithMissingCategory_ThrowsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new TransactionService(dbContext);

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.CreateAsync(
            123,
            "Lunch",
            null,
            15m,
            new DateOnly(2026, 1, 5)));
    }

    [Fact]
    public async Task UpdateTransaction_DoesNotChangeCategoryId()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var firstCategory = new Category { Name = "Food", Type = CategoryType.Expense };
        var secondCategory = new Category { Name = "Salary", Type = CategoryType.Income };
        dbContext.Categories.AddRange(firstCategory, secondCategory);
        await dbContext.SaveChangesAsync();
        var service = new TransactionService(dbContext);
        var created = await service.CreateAsync(
            firstCategory.Id,
            "Lunch",
            null,
            15m,
            new DateOnly(2026, 1, 5));

        var updated = await service.UpdateAsync(
            created.Id,
            "Lunch",
            null,
            18m,
            new DateOnly(2026, 1, 6));

        Assert.Equal(firstCategory.Id, updated.CategoryId);
        Assert.NotEqual(secondCategory.Id, updated.CategoryId);
    }

    [Fact]
    public void CreateRequest_RejectsNonPositiveAmountAndBlankTitle()
    {
        var request = new TransactionCreateRequest
        {
            CategoryId = 1,
            Title = "   ",
            Amount = 0m,
            TransactionDate = new DateOnly(2026, 1, 5)
        };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(request.Title)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(request.Amount)));
    }

    [Fact]
    public void UpdateRequest_RequiresDescriptionPropertyButAllowsNull()
    {
        var missingDescription = new TransactionUpdateRequest
        {
            Title = "Lunch",
            Amount = 15m,
            TransactionDate = new DateOnly(2026, 1, 5)
        };
        var suppliedNullDescription = new TransactionUpdateRequest
        {
            Title = "Lunch",
            Description = null,
            Amount = 15m,
            TransactionDate = new DateOnly(2026, 1, 5)
        };

        Assert.False(IsValid(missingDescription));
        Assert.True(IsValid(suppliedNullDescription));
    }

    private static bool IsValid(object value)
    {
        return Validator.TryValidateObject(
            value,
            new ValidationContext(value),
            new List<ValidationResult>(),
            validateAllProperties: true);
    }
}
