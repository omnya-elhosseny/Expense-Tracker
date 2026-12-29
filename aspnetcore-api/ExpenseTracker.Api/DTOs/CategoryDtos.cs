using System.ComponentModel.DataAnnotations;
using ExpenseTracker.Api.Entities;

namespace ExpenseTracker.Api.DTOs;

public sealed class CategoryCreateRequest
{
    private string _name = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    [Required]
    [EnumDataType(typeof(CategoryType))]
    public CategoryType? Type { get; set; }
}

public sealed class CategoryUpdateRequest
{
    private string _name = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    [Required]
    [EnumDataType(typeof(CategoryType))]
    public CategoryType? Type { get; set; }
}

public sealed record CategoryResponse(int Id, string Name, CategoryType Type);
