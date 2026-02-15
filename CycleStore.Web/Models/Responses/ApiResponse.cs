namespace CycleStore.Web.Models.Responses;

/// <summary>
/// Standard API response wrapper for successful operations
/// </summary>
/// <typeparam name="T">The type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the request was successful
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// The response data
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Optional message providing additional context
    /// </summary>
    /// <example>Product retrieved successfully</example>
    public string? Message { get; set; }

    /// <summary>
    /// Timestamp of the response
    /// </summary>
    /// <example>2024-02-16T10:30:00Z</example>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Correlation ID for request tracing
    /// </summary>
    /// <example>550e8400-e29b-41d4-a716-446655440000</example>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// API version that handled this request
    /// </summary>
    /// <example>1.0</example>
    public string? ApiVersion { get; set; }

    /// <summary>
    /// HATEOAS links for related resources (optional)
    /// </summary>
    public Dictionary<string, string>? Links { get; set; }

    /// <summary>
    /// Creates a successful response
    /// </summary>
    public static ApiResponse<T> SuccessResponse(T data, string? message = null, string? correlationId = null, string? apiVersion = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message,
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            ApiVersion = apiVersion
        };
    }

    /// <summary>
    /// Creates a successful response with HATEOAS links
    /// </summary>
    public static ApiResponse<T> SuccessResponseWithLinks(T data, Dictionary<string, string> links, string? message = null, string? correlationId = null, string? apiVersion = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message,
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            ApiVersion = apiVersion,
            Links = links
        };
    }
}

/// <summary>
/// Standard API response for successful operations without data
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    /// <summary>
    /// Creates a successful response without data
    /// </summary>
    public static ApiResponse SuccessResponse(string? message = null, string? correlationId = null, string? apiVersion = null)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            ApiVersion = apiVersion
        };
    }
}
