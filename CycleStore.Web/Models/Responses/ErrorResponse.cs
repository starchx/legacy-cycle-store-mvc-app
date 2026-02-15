namespace CycleStore.Web.Models.Responses;

/// <summary>
/// Standard API response for error scenarios
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Indicates whether the request was successful (always false for errors)
    /// </summary>
    /// <example>false</example>
    public bool Success { get; set; } = false;

    /// <summary>
    /// Error message describing what went wrong
    /// </summary>
    /// <example>Product not found</example>
    public string? Message { get; set; }

    /// <summary>
    /// Detailed error description for debugging
    /// </summary>
    /// <example>Product with ID 123 does not exist in the database</example>
    public string? Detail { get; set; }

    /// <summary>
    /// HTTP status code
    /// </summary>
    /// <example>404</example>
    public int StatusCode { get; set; }

    /// <summary>
    /// Error code for client-side handling
    /// </summary>
    /// <example>PRODUCT_NOT_FOUND</example>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Timestamp when the error occurred
    /// </summary>
    /// <example>2024-02-16T10:30:00Z</example>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Correlation ID for request tracing
    /// </summary>
    /// <example>550e8400-e29b-41d4-a716-446655440000</example>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Request path where the error occurred
    /// </summary>
    /// <example>/api/v1/products/123</example>
    public string? Path { get; set; }

    /// <summary>
    /// Stack trace (only in development environment)
    /// </summary>
    public string? StackTrace { get; set; }

    /// <summary>
    /// Additional error metadata
    /// </summary>
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>
    /// Creates a standard error response
    /// </summary>
    public static ErrorResponse Create(
        string message,
        int statusCode,
        string? detail = null,
        string? errorCode = null,
        string? correlationId = null,
        string? path = null,
        string? stackTrace = null,
        Dictionary<string, object>? metadata = null)
    {
        return new ErrorResponse
        {
            Success = false,
            Message = message,
            Detail = detail,
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            Path = path,
            StackTrace = stackTrace,
            Metadata = metadata
        };
    }
}
