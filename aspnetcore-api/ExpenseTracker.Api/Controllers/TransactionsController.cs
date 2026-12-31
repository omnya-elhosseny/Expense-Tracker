using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Entities;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/v1/transactions")]
[Produces("application/json")]
public sealed class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(TransactionPageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransactionPageResponse>> GetAll(
        [FromQuery] TransactionQueryParameters query,
        CancellationToken cancellationToken)
    {
        var response = await transactionService.GetAllAsync(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionService.GetByIdAsync(id, cancellationToken);
        return Ok(ToResponse(transaction));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> Create(
        [FromBody] TransactionCreateRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionService.CreateAsync(
            request.CategoryId!.Value,
            request.Title,
            request.Description,
            request.Amount,
            request.TransactionDate!.Value,
            cancellationToken);
        var response = ToResponse(transaction);

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> Update(
        int id,
        [FromBody] TransactionUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionService.UpdateAsync(
            id,
            request.Title,
            request.Description,
            request.Amount,
            request.TransactionDate!.Value,
            cancellationToken);

        return Ok(ToResponse(transaction));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await transactionService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private static TransactionResponse ToResponse(Transaction transaction)
    {
        return new TransactionResponse(
            transaction.Id,
            transaction.CategoryId,
            transaction.Category.Name,
            transaction.Category.Type,
            transaction.Title,
            transaction.Description,
            transaction.Amount,
            transaction.TransactionDate);
    }
}
