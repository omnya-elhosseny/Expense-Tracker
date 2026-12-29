namespace ExpenseTracker.Api.Errors;

public sealed class ResourceNotFoundException(string message) : Exception(message);
