
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using System.Text.Json;
using System.Text.Json.Serialization;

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
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));
    });
builder.Services.AddScoped<IInitialCategorySeeder, InitialCategorySeeder>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ISummaryService, SummaryService>();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => string.IsNullOrWhiteSpace(entry.Key)
                    ? "request"
                    : JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The supplied value is invalid."
                        : error.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(new ApiErrorResponse(
            StatusCodes.Status400BadRequest,
            "VALIDATION_ERROR",
            "One or more validation errors occurred.",
            errors));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ExpenseDbContext>();
    var canConnect = false;
    try
    {
        canConnect = await dbContext.Database.CanConnectAsync();
        Console.WriteLine(
            $"PostgreSQL connection: {(canConnect ? "SUCCESS" : "FAILED")}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"PostgreSQL connection failed: {ex.Message}");
    }

    if (canConnect)
    {
        var categorySeeder = scope.ServiceProvider
            .GetRequiredService<IInitialCategorySeeder>();
        await categorySeeder.SeedAsync();
    }
}

// Configure HTTP request pipeline.
app.UseExceptionHandler();
app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;
    var (code, message) = response.StatusCode switch
    {
        StatusCodes.Status400BadRequest =>
            ("VALIDATION_ERROR", "One or more validation errors occurred."),
        StatusCodes.Status404NotFound =>
            ("RESOURCE_NOT_FOUND", "The requested resource was not found."),
        StatusCodes.Status409Conflict =>
            ("RESOURCE_CONFLICT", "The request conflicts with existing data."),
        StatusCodes.Status500InternalServerError =>
            ("INTERNAL_SERVER_ERROR", "An unexpected error occurred."),
        _ => (null, null)
    };

    if (code is not null && message is not null)
    {
        await response.WriteAsJsonAsync(new ApiErrorResponse(
            response.StatusCode,
            code,
            message,
            new Dictionary<string, string[]>()));
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
