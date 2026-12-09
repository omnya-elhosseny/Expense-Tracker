using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.MinimalApi.Data;
public class ExpenseDbContext : DbContext
{
    public ExpenseDbContext(
        DbContextOptions<ExpenseDbContext> options)
        : base(options)
    {
    }
}
