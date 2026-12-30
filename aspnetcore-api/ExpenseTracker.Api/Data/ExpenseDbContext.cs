using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Data;

public class ExpenseDbContext : DbContext
{
    public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    public DbSet<SeedHistory> SeedHistory => Set<SeedHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories", table =>
                table.HasCheckConstraint(
                    "ck_categories_name_not_blank",
                    "length(trim(name)) > 0"));

            entity.HasKey(category => category.Id)
                .HasName("pk_categories");

            entity.Property(category => category.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(category => category.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(category => category.Type)
                .HasColumnName("type")
                .HasColumnType("category_type")
                .IsRequired();

            entity.HasIndex(category => new { category.Name, category.Type })
                .IsUnique()
                .HasDatabaseName("uq_categories_name_type");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("transactions", table =>
            {
                table.HasCheckConstraint(
                    "ck_transactions_title_not_blank",
                    "length(trim(title)) > 0");
                table.HasCheckConstraint(
                    "ck_transactions_amount_positive",
                    "amount > 0");
            });

            entity.HasKey(transaction => transaction.Id)
                .HasName("pk_transactions");

            entity.Property(transaction => transaction.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(transaction => transaction.CategoryId)
                .HasColumnName("category_id")
                .IsRequired();

            entity.Property(transaction => transaction.Title)
                .HasColumnName("title")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(transaction => transaction.Description)
                .HasColumnName("description")
                .HasMaxLength(500);

            entity.Property(transaction => transaction.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(transaction => transaction.TransactionDate)
                .HasColumnName("transaction_date")
                .HasColumnType("date")
                .IsRequired();

            entity.HasOne(transaction => transaction.Category)
                .WithMany(category => category.Transactions)
                .HasForeignKey(transaction => transaction.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_transactions_category");
        });

        modelBuilder.Entity<SeedHistory>(entity =>
        {
            entity.ToTable("seed_history");

            entity.HasKey(seed => seed.SeedKey)
                .HasName("pk_seed_history");

            entity.Property(seed => seed.SeedKey)
                .HasColumnName("seed_key")
                .HasMaxLength(100)
                .IsRequired();
        });
    }
}
