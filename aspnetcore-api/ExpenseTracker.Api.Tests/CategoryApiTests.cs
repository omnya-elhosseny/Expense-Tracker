using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ExpenseTracker.Api.Tests.TestInfrastructure;

namespace ExpenseTracker.Api.Tests;

public sealed class CategoryApiTests
{
    [Fact]
    public async Task CategoryWorkflow_CreatesReadsUpdatesAndDeletes()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();

        var categoryId = await TransactionApiTests.CreateCategoryAsync(
            client,
            "  Integration Category  ",
            "Expense");
        using var listResponse = await client.GetAsync("/api/v1/categories");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        using var listJson = JsonDocument.Parse(await listResponse.Content.ReadAsStringAsync());
        Assert.Contains(
            listJson.RootElement.EnumerateArray(),
            item => item.GetProperty("id").GetInt32() == categoryId);

        using var getResponse = await client.GetAsync($"/api/v1/categories/{categoryId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        using var getJson = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.Equal("Integration Category", getJson.RootElement.GetProperty("name").GetString());
        Assert.Equal("Expense", getJson.RootElement.GetProperty("type").GetString());

        using var updateResponse = await client.PutAsJsonAsync(
            $"/api/v1/categories/{categoryId}",
            new { name = "Renamed Integration Category", type = "Income" });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        using var deleteResponse = await client.DeleteAsync($"/api/v1/categories/{categoryId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task DuplicateCategoryAndReferencedDelete_ReturnConsistentConflictErrors()
    {
        using var factory = new ExpenseTrackerApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
        var categoryId = await TransactionApiTests.CreateCategoryAsync(
            client,
            "Integration Conflict Category",
            "Expense");

        using var duplicateResponse = await client.PostAsJsonAsync(
            "/api/v1/categories",
            new { name = "Integration Conflict Category", type = "Expense" });
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
        await TransactionApiTests.AssertApiErrorAsync(
            duplicateResponse,
            409,
            "RESOURCE_CONFLICT");

        await TransactionApiTests.CreateTransactionAsync(
            client,
            categoryId,
            "Referenced expense",
            12m,
            "2026-01-05");
        using var deleteResponse = await client.DeleteAsync($"/api/v1/categories/{categoryId}");
        Assert.Equal(HttpStatusCode.Conflict, deleteResponse.StatusCode);
        await TransactionApiTests.AssertApiErrorAsync(
            deleteResponse,
            409,
            "RESOURCE_CONFLICT");
    }
}
