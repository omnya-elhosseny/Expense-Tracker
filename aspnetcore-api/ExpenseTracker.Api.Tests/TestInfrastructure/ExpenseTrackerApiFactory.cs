using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ExpenseTracker.Api.Tests.TestInfrastructure;

internal sealed class ExpenseTrackerApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public ExpenseTrackerApiFactory()
    {
        _connection.Open();
    }

    public async Task InitializeDatabaseAsync()
    {
        var options = new DbContextOptionsBuilder<ExpenseDbContext>()
            .UseSqlite(_connection)
            .Options;
        await using var dbContext = new ExpenseDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<ExpenseDbContext>>();
            services.RemoveAll<DbContextOptions<ExpenseDbContext>>();
            services.RemoveAll<ExpenseDbContext>();
            services.AddDbContext<ExpenseDbContext>(options => options.UseSqlite(_connection));
            services.RemoveAll<IInitialCategorySeeder>();
            services.AddSingleton<IInitialCategorySeeder, NoOpInitialCategorySeeder>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

internal sealed class NoOpInitialCategorySeeder : IInitialCategorySeeder
{
    public Task SeedAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
