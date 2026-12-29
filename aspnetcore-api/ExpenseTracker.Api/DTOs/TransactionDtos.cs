using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ExpenseTracker.Api.Entities;

namespace ExpenseTracker.Api.DTOs;

public sealed class TransactionCreateRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    private string _title = string.Empty;

    [Required]
    [StringLength(150)]
    public string Title
    {
        get => _title;
        set => _title = value?.Trim() ?? string.Empty;
    }

    private string? _description;

    [StringLength(500)]
    public string? Description
    {
        get => _description;
        set => _description = value?.Trim();
    }

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly? TransactionDate { get; set; }
}

public sealed class TransactionUpdateRequest : IValidatableObject
{
    private string _title = string.Empty;

    [Required]
    [StringLength(150)]
    public string Title
    {
        get => _title;
        set => _title = value?.Trim() ?? string.Empty;
    }

    private string? _description;

    [StringLength(500)]
    public string? Description
    {
        get => _description;
        set
        {
            _description = value?.Trim();
            DescriptionWasProvided = true;
        }
    }

    [JsonIgnore]
    public bool DescriptionWasProvided { get; private set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly? TransactionDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!DescriptionWasProvided)
        {
            yield return new ValidationResult(
                "The description field is required.",
                new[] { nameof(Description) });
        }
    }
}

public sealed record TransactionResponse(
    int Id,
    int CategoryId,
    string CategoryName,
    CategoryType Type,
    string Title,
    string? Description,
    decimal Amount,
    DateOnly TransactionDate);

public sealed record TransactionPageResponse(
    IReadOnlyList<TransactionResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
