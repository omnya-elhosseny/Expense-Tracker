using Microsoft.AspNetCore.Diagnostics;

namespace ExpenseTracker.Api.Errors;

public sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, code, message) = exception switch
        {
            ResourceNotFoundException notFound =>
                (StatusCodes.Status404NotFound, "RESOURCE_NOT_FOUND", notFound.Message),
            ResourceConflictException conflict =>
                (StatusCodes.Status409Conflict, "RESOURCE_CONFLICT", conflict.Message),
            _ =>
                (StatusCodes.Status500InternalServerError,
                    "INTERNAL_SERVER_ERROR",
                    "An unexpected error occurred.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "An unhandled API exception occurred.");
        }
        else
        {
            logger.LogWarning("API request failed with {StatusCode}: {Message}", status, message);
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ApiErrorResponse(status, code, message, new Dictionary<string, string[]>()),
            cancellationToken);

        return true;
    }
}
