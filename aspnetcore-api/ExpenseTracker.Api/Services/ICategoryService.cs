using ExpenseTracker.Api.Entities;

namespace ExpenseTracker.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Category> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Category> CreateAsync(
        string name,
        CategoryType type,
        CancellationToken cancellationToken = default);

    Task<Category> UpdateAsync(
        int id,
        string name,
        CategoryType type,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
