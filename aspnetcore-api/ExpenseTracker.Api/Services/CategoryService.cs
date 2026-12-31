using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ExpenseTracker.Api.Services;

public sealed class CategoryService(ExpenseDbContext dbContext) : ICategoryService
{
    private const string DuplicateCategoryConstraint = "uq_categories_name_type";
    private const string CategoryForeignKeyConstraint = "fk_transactions_category";

    public async Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(category => category.Id == id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Category with id {id} was not found.");
    }

    public async Task<Category> CreateAsync(
        string name,
        CategoryType type,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();
        var exists = await dbContext.Categories.AnyAsync(
            category => category.Name == normalizedName && category.Type == type,
            cancellationToken);

        if (exists)
        {
            throw DuplicateCategory(normalizedName, type);
        }

        var category = new Category { Name = normalizedName, Type = type };
        dbContext.Categories.Add(category);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(
                   exception,
                   PostgresErrorCodes.UniqueViolation,
                   DuplicateCategoryConstraint))
        {
            throw DuplicateCategory(normalizedName, type);
        }

        return category;
    }

    public async Task<Category> UpdateAsync(
        int id,
        string name,
        CategoryType type,
        CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Category with id {id} was not found.");

        var normalizedName = name.Trim();
        var duplicateExists = await dbContext.Categories.AnyAsync(
            item => item.Id != id && item.Name == normalizedName && item.Type == type,
            cancellationToken);

        if (duplicateExists)
        {
            throw DuplicateCategory(normalizedName, type);
        }

        if (category.Type != type && await dbContext.Transactions
                .AnyAsync(transaction => transaction.CategoryId == id, cancellationToken))
        {
            throw new ResourceConflictException(
                "A category's type cannot be changed while transactions reference it.");
        }

        category.Name = normalizedName;
        category.Type = type;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(
                   exception,
                   PostgresErrorCodes.UniqueViolation,
                   DuplicateCategoryConstraint))
        {
            throw DuplicateCategory(normalizedName, type);
        }

        return category;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Category with id {id} was not found.");

        var isReferenced = await dbContext.Transactions
            .AnyAsync(transaction => transaction.CategoryId == id, cancellationToken);

        if (isReferenced)
        {
            throw new ResourceConflictException(
                "A category cannot be deleted while transactions reference it.");
        }

        dbContext.Categories.Remove(category);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(
                   exception,
                   PostgresErrorCodes.ForeignKeyViolation,
                   CategoryForeignKeyConstraint))
        {
            throw new ResourceConflictException(
                "A category cannot be deleted while transactions reference it.");
        }
    }

    private static ResourceConflictException DuplicateCategory(string name, CategoryType type)
    {
        return new ResourceConflictException(
            $"A category named '{name}' with type '{type}' already exists.");
    }

    private static bool IsConstraintViolation(
        DbUpdateException exception,
        string sqlState,
        string constraintName)
    {
        return exception.GetBaseException() is PostgresException postgresException
            && postgresException.SqlState == sqlState
            && postgresException.ConstraintName == constraintName;
    }
}
