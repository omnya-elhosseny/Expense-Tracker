namespace ExpenseTracker.Api.Services;

public interface IInitialCategorySeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
