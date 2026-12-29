namespace ExpenseTracker.Api.DTOs;

public sealed record SummaryResponse(
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance);
