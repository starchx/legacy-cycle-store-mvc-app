namespace CycleStore.Web.Models.Responses;

/// <summary>
/// Standard API response for validation errors
/// </summary>
public class ValidationErrorResponse : ErrorResponse
{
    /// <summary>
    /// Collection of validation errors grouped by field name
    /// </summary>
    /// <example>
    /// {
    ///   "Name": ["Product name is required", "Product name must be at least 3 characters"],
    ///   "Price": ["Price must be greater than 0"]
    /// }
    /// </example>
    public Dictionary<string, string[]>? Errors { get; set; }

    /// <summary>
    /// Total count of validation errors
    /// </summary>
    /// <example>3</example>
    public int ErrorCount => Errors?.Sum(e => e.Value.Length) ?? 0;

    /// <summary>
    /// Creates a validation error response
    /// </summary>
    public static ValidationErrorResponse Create(
        Dictionary<string, string[]> errors,
        string? message = null,
        string? correlationId = null,
        string? path = null)
    {
        return new ValidationErrorResponse
        {
            Success = false,
            Message = message ?? "One or more validation errors occurred",
            StatusCode = 400,
            ErrorCode = "VALIDATION_ERROR",
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId,
            Path = path,
            Errors = errors
        };
    }

    /// <summary>
    /// Creates a validation error response from ModelState
    /// </summary>
    public static ValidationErrorResponse FromModelState(
        Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary modelState,
        string? correlationId = null,
        string? path = null)
    {
        var errors = modelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
            );

        return Create(errors, correlationId: correlationId, path: path);
    }
}
