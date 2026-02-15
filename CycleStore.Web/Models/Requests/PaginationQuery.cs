using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Requests;

/// <summary>
/// Base query parameters for pagination
/// </summary>
public class PaginationQuery
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1")]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Number of items per page (max 100)
    /// </summary>
    /// <example>10</example>
    [Range(1, MaxPageSize, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}

/// <summary>
/// Query parameters for sorting
/// </summary>
public class SortingQuery
{
    /// <summary>
    /// Field name to sort by
    /// </summary>
    /// <example>Name</example>
    public string? SortBy { get; set; }

    /// <summary>
    /// Sort direction (asc or desc)
    /// </summary>
    /// <example>asc</example>
    [RegularExpression("^(asc|desc)$", ErrorMessage = "Sort order must be 'asc' or 'desc'")]
    public string SortOrder { get; set; } = "asc";

    /// <summary>
    /// Gets whether sorting is descending
    /// </summary>
    public bool IsDescending => SortOrder?.ToLower() == "desc";
}

/// <summary>
/// Combined query parameters for pagination, sorting, and filtering
/// </summary>
public class QueryParameters : PaginationQuery
{
    /// <summary>
    /// Field name to sort by
    /// </summary>
    /// <example>Name</example>
    public string? SortBy { get; set; }

    /// <summary>
    /// Sort direction (asc or desc)
    /// </summary>
    /// <example>asc</example>
    [RegularExpression("^(asc|desc)$", ErrorMessage = "Sort order must be 'asc' or 'desc'")]
    public string SortOrder { get; set; } = "asc";

    /// <summary>
    /// Search term for filtering results
    /// </summary>
    /// <example>mountain bike</example>
    public string? Search { get; set; }

    /// <summary>
    /// Filter by category
    /// </summary>
    /// <example>Bikes</example>
    public string? Category { get; set; }

    /// <summary>
    /// Minimum price filter
    /// </summary>
    /// <example>100.00</example>
    [Range(0, double.MaxValue, ErrorMessage = "Minimum price must be non-negative")]
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// Maximum price filter
    /// </summary>
    /// <example>1000.00</example>
    [Range(0, double.MaxValue, ErrorMessage = "Maximum price must be non-negative")]
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// Gets whether sorting is descending
    /// </summary>
    public bool IsDescending => SortOrder?.ToLower() == "desc";
}
