using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/v1/summary")]
[Produces("application/json")]
public sealed class SummaryController(ISummaryService summaryService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(SummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SummaryResponse>> GetSummary(
        [FromQuery] SummaryQueryParameters query,
        CancellationToken cancellationToken)
    {
        var summary = await summaryService.GetSummaryAsync(
            query.StartDate,
            query.EndDate,
            cancellationToken);

        return Ok(summary);
    }
}
