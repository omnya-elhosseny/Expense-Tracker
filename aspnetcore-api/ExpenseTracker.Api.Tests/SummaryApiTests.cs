using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class SummaryApiTests
{
    [Fact]
    public async Task SummaryEndpoint_ReturnsInclusiveDateTotalsAndBalance()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
        var incomeCategoryId = await TransactionApiTests.CreateCategoryAsync(
            client,
            "Integration Income",
            "Income");
        var expenseCategoryId = await TransactionApiTests.CreateCategoryAsync(
            client,
            "Integration Expense",
            "Expense");
        await TransactionApiTests.CreateTransactionAsync(
            client,
            incomeCategoryId,
            "In range income",
            100m,
            "2026-01-05");
        await TransactionApiTests.CreateTransactionAsync(
            client,
            expenseCategoryId,
            "In range expense",
            25m,
            "2026-01-06");
        await TransactionApiTests.CreateTransactionAsync(
            client,
            expenseCategoryId,
            "Out of range expense",
            90m,
            "2026-01-07");

        using var response = await client.GetAsync(
            "/api/v1/summary?startDate=2026-01-05&endDate=2026-01-06");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(100m, json.RootElement.GetProperty("totalIncome").GetDecimal());
        Assert.Equal(25m, json.RootElement.GetProperty("totalExpenses").GetDecimal());
        Assert.Equal(75m, json.RootElement.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task SummaryEndpoint_WithReversedDateRange_ReturnsValidationError()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/v1/summary?startDate=2026-02-01&endDate=2026-01-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await TransactionApiTests.AssertApiErrorAsync(response, 400, "VALIDATION_ERROR");
    }
}
