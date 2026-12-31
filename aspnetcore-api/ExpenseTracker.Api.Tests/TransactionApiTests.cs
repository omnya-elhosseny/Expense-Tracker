using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class TransactionApiTests
{
    [Fact]
    public async Task TransactionWorkflow_UsesContractStatusesAndResponseShape()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
        var categoryId = await CreateCategoryAsync(client, "Integration Food", "Expense");

        using var createResponse = await client.PostAsJsonAsync("/api/v1/transactions", new
        {
            categoryId,
            title = "  Lunch  ",
            description = "  Team meal  ",
            amount = 22.50m,
            transactionDate = "2026-01-15"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var transactionId = createdJson.RootElement.GetProperty("id").GetInt32();
        Assert.Equal("Lunch", createdJson.RootElement.GetProperty("title").GetString());
        Assert.Equal("Integration Food", createdJson.RootElement.GetProperty("categoryName").GetString());
        Assert.Equal("Expense", createdJson.RootElement.GetProperty("type").GetString());

        using var getResponse = await client.GetAsync($"/api/v1/transactions/{transactionId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var invalidUpdate = await client.PutAsJsonAsync(
            $"/api/v1/transactions/{transactionId}",
            new
            {
                categoryId,
                title = "Lunch",
                description = (string?)null,
                amount = 24m,
                transactionDate = "2026-01-16"
            });
        Assert.Equal(HttpStatusCode.BadRequest, invalidUpdate.StatusCode);
        await AssertApiErrorAsync(invalidUpdate, 400, "VALIDATION_ERROR");

        using var updateResponse = await client.PutAsJsonAsync(
            $"/api/v1/transactions/{transactionId}",
            new
            {
                title = "Dinner",
                description = (string?)null,
                amount = 24m,
                transactionDate = "2026-01-16"
            });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        using var deleteResponse = await client.DeleteAsync($"/api/v1/transactions/{transactionId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var missingResponse = await client.GetAsync($"/api/v1/transactions/{transactionId}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
        await AssertApiErrorAsync(missingResponse, 404, "RESOURCE_NOT_FOUND");
    }

    [Fact]
    public async Task ListTransactions_FiltersSortsAndPaginatesBeforeReturningItems()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
        var categoryId = await CreateCategoryAsync(client, "Integration Meals", "Expense");
        await CreateTransactionAsync(client, categoryId, "Lunch", 20m, "2026-01-05");
        await CreateTransactionAsync(client, categoryId, "lunch outside", 10m, "2026-01-08");
        await CreateTransactionAsync(client, categoryId, "Coffee", 5m, "2026-01-07");

        using var response = await client.GetAsync(
            $"/api/v1/transactions?categoryId={categoryId}&startDate=2026-01-05&endDate=2026-01-08&search=LUNCH&sortBy=amount&sortDirection=ASC&page=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal(2, root.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, root.GetProperty("totalPages").GetInt32());
        Assert.Equal(1, root.GetProperty("page").GetInt32());
        Assert.Equal(1, root.GetProperty("pageSize").GetInt32());
        Assert.Equal("lunch outside", root.GetProperty("items")[0].GetProperty("title").GetString());

        using var outOfRangeResponse = await client.GetAsync(
            $"/api/v1/transactions?categoryId={categoryId}&search=lunch&page=8&pageSize=1");
        using var outOfRangeJson = JsonDocument.Parse(await outOfRangeResponse.Content.ReadAsStringAsync());
        Assert.Empty(outOfRangeJson.RootElement.GetProperty("items").EnumerateArray());
        Assert.Equal(8, outOfRangeJson.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(2, outOfRangeJson.RootElement.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task ListTransactions_WithReversedDateRange_ReturnsValidationError()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/v1/transactions?startDate=2026-02-01&endDate=2026-01-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertApiErrorAsync(response, 400, "VALIDATION_ERROR");
    }

    internal static async Task<int> CreateCategoryAsync(
        HttpClient client,
        string name,
        string type)
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/categories",
            new { name, type });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("id").GetInt32();
    }

    internal static async Task CreateTransactionAsync(
        HttpClient client,
        int categoryId,
        string title,
        decimal amount,
        string transactionDate)
    {
        using var response = await client.PostAsJsonAsync(
            "/api/v1/transactions",
            new { categoryId, title, amount, transactionDate });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    internal static async Task AssertApiErrorAsync(
        HttpResponseMessage response,
        int status,
        string code)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(status, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(code, json.RootElement.GetProperty("code").GetString());
        Assert.True(json.RootElement.GetProperty("errors").ValueKind == JsonValueKind.Object);
    }
}
