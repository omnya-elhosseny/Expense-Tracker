using ExpenseTracker.Api.DTOs;

namespace ExpenseTracker.Api.Services;

public interface ISummaryService
{
    Task<SummaryResponse> GetSummaryAsync(
        DateOnly? startDate,
        DateOnly? endDate,
        CancellationToken cancellationToken = default);
}
