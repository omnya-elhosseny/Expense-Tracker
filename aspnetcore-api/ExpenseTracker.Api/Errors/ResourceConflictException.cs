namespace ExpenseTracker.Api.Errors;

public sealed class ResourceConflictException(string message) : Exception(message);
