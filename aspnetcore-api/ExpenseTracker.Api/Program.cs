
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;

var builder = WebApplication.CreateBuilder(args);

// Get connection string from configuration.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

// Register PostgreSQL database context.
builder.Services.AddDbContext<ExpenseDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
        npgsqlOptions.MapEnum<CategoryType>(
            "category_type",
            nameTranslator: new NpgsqlNullNameTranslator())));

// Register application services.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ExpenseDbContext>();
    try
    {
        var canConnect = dbContext.Database.CanConnect();
        Console.WriteLine(
            $"PostgreSQL connection: {(canConnect ? "SUCCESS" : "FAILED")}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"PostgreSQL connection failed: {ex.Message}");
    }
}

// Configure HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
