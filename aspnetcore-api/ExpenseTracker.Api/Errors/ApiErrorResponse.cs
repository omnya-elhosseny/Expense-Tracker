namespace ExpenseTracker.Api.Errors;

public sealed record ApiErrorResponse(
    int Status,
    string Code,
    string Message,
    IReadOnlyDictionary<string, string[]> Errors);
