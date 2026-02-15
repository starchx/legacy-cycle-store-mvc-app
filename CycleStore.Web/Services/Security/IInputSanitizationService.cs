namespace CycleStore.Web.Services.Security;

/// <summary>
/// Interface for input sanitization to prevent XSS and injection attacks
/// </summary>
public interface IInputSanitizationService
{
    /// <summary>
    /// Sanitizes HTML content to prevent XSS attacks
    /// </summary>
    string SanitizeHtml(string input);

    /// <summary>
    /// Sanitizes SQL input to prevent SQL injection (use parameterized queries instead when possible)
    /// </summary>
    string SanitizeSql(string input);

    /// <summary>
    /// Sanitizes file paths to prevent directory traversal attacks
    /// </summary>
    string SanitizeFilePath(string input);

    /// <summary>
    /// Validates and sanitizes email addresses
    /// </summary>
    string? SanitizeEmail(string input);

    /// <summary>
    /// Validates and sanitizes URLs
    /// </summary>
    string? SanitizeUrl(string input);

    /// <summary>
    /// Removes or encodes dangerous characters from input
    /// </summary>
    string RemoveDangerousCharacters(string input);

    /// <summary>
    /// Validates that input matches expected pattern (alphanumeric, etc.)
    /// </summary>
    bool IsValidInput(string input, string pattern);
}
