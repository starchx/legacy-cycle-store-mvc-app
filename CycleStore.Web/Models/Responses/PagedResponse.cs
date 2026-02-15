namespace CycleStore.Web.Models.Responses;

/// <summary>
/// Standard paginated API response
/// </summary>
/// <typeparam name="T">The type of data being returned</typeparam>
public class PagedResponse<T> : ApiResponse<IEnumerable<T>>
{
    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    /// <example>1</example>
    public int PageNumber { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    /// <example>10</example>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    /// <example>100</example>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    /// <example>10</example>
    public int TotalPages { get; set; }

    /// <summary>
    /// Indicates if there is a previous page
    /// </summary>
    /// <example>false</example>
    public bool HasPreviousPage { get; set; }

    /// <summary>
    /// Indicates if there is a next page
    /// </summary>
    /// <example>true</example>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// Link to the first page (HATEOAS)
    /// </summary>
    /// <example>/api/v1/products?pageNumber=1&amp;pageSize=10</example>
    public string? FirstPageUrl { get; set; }

    /// <summary>
    /// Link to the last page (HATEOAS)
    /// </summary>
    /// <example>/api/v1/products?pageNumber=10&amp;pageSize=10</example>
    public string? LastPageUrl { get; set; }

    /// <summary>
    /// Link to the previous page (HATEOAS)
    /// </summary>
    public string? PreviousPageUrl { get; set; }

    /// <summary>
    /// Link to the next page (HATEOAS)
    /// </summary>
    /// <example>/api/v1/products?pageNumber=2&amp;pageSize=10</example>
    public string? NextPageUrl { get; set; }

    /// <summary>
    /// Creates a paginated response
    /// </summary>
    public static PagedResponse<T> Create(
        IEnumerable<T> data,
        int pageNumber,
        int pageSize,
        int totalCount,
        string? baseUrl = null,
        string? correlationId = null,
        string? apiVersion = null)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var hasNextPage = pageNumber < totalPages;
        var hasPreviousPage = pageNumber > 1;

        var response = new PagedResponse<T>
        {
            Success = true,
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasNextPage = hasNextPage,
            HasPreviousPage = hasPreviousPage,
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            ApiVersion = apiVersion
        };

        // Generate HATEOAS links if baseUrl is provided
        if (!string.IsNullOrEmpty(baseUrl))
        {
            response.FirstPageUrl = $"{baseUrl}?pageNumber=1&pageSize={pageSize}";
            response.LastPageUrl = $"{baseUrl}?pageNumber={totalPages}&pageSize={pageSize}";

            if (hasPreviousPage)
            {
                response.PreviousPageUrl = $"{baseUrl}?pageNumber={pageNumber - 1}&pageSize={pageSize}";
            }

            if (hasNextPage)
            {
                response.NextPageUrl = $"{baseUrl}?pageNumber={pageNumber + 1}&pageSize={pageSize}";
            }
        }

        return response;
    }
}
