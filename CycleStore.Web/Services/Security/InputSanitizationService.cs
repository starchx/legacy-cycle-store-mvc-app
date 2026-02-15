using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace CycleStore.Web.Services.Security;

/// <summary>
/// Service for sanitizing user input to prevent injection attacks
/// </summary>
public class InputSanitizationService : IInputSanitizationService
{
    private readonly ILogger<InputSanitizationService> _logger;

    // Regex patterns for validation
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex UrlRegex = new(
        @"^https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex SqlDangerousPatterns = new(
        @"('|(--)|;|\/\*|\*\/|xp_|sp_|exec|execute|union|select|insert|update|delete|drop|create|alter|grant|revoke)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // Dangerous HTML tags and attributes
    private static readonly HashSet<string> DangerousTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "script", "iframe", "object", "embed", "applet", "meta", "link", "style", "form"
    };

    private static readonly HashSet<string> DangerousAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "onclick", "onerror", "onload", "onmouseover", "onfocus", "onblur", "onchange", "onsubmit"
    };

    public InputSanitizationService(ILogger<InputSanitizationService> logger)
    {
        _logger = logger;
    }

    public string SanitizeHtml(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        try
        {
            // Basic HTML encoding to prevent XSS
            var sanitized = HttpUtility.HtmlEncode(input);

            // Remove dangerous tags (case-insensitive)
            foreach (var tag in DangerousTags)
            {
                sanitized = Regex.Replace(sanitized, $"<{tag}[^>]*>.*?</{tag}>", "", RegexOptions.IgnoreCase);
                sanitized = Regex.Replace(sanitized, $"<{tag}[^>]*/>", "", RegexOptions.IgnoreCase);
            }

            // Remove dangerous event handlers
            foreach (var attr in DangerousAttributes)
            {
                sanitized = Regex.Replace(sanitized, $@"{attr}\s*=\s*[""'][^""']*[""']", "", RegexOptions.IgnoreCase);
            }

            // Remove javascript: protocol from links
            sanitized = Regex.Replace(sanitized, @"javascript:", "", RegexOptions.IgnoreCase);

            return sanitized;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error sanitizing HTML input");
            return HttpUtility.HtmlEncode(input); // Fallback to simple encoding
        }
    }

    public string SanitizeSql(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Note: This is a fallback. Always use parameterized queries!
        _logger.LogWarning("SQL sanitization called - prefer parameterized queries instead");

        // Remove dangerous SQL patterns
        var sanitized = SqlDangerousPatterns.Replace(input, "");

        // Escape single quotes
        sanitized = sanitized.Replace("'", "''");

        return sanitized;
    }

    public string SanitizeFilePath(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Remove directory traversal patterns
        var sanitized = input
            .Replace("..", "")
            .Replace("./", "")
            .Replace(".\\", "")
            .Replace("~/", "")
            .Replace("~\\", "");

        // Remove path separators at the beginning
        sanitized = sanitized.TrimStart('/', '\\');

        // Get just the filename if a full path is provided
        if (Path.IsPathRooted(sanitized))
        {
            sanitized = Path.GetFileName(sanitized);
        }

        // Remove invalid filename characters
        var invalidChars = Path.GetInvalidFileNameChars();
        foreach (var c in invalidChars)
        {
            sanitized = sanitized.Replace(c.ToString(), "");
        }

        return sanitized;
    }

    public string? SanitizeEmail(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        var trimmed = input.Trim().ToLowerInvariant();

        if (!EmailRegex.IsMatch(trimmed))
        {
            _logger.LogWarning("Invalid email format: {Email}", input);
            return null;
        }

        // Additional sanitization
        var sanitized = trimmed
            .Replace("<", "")
            .Replace(">", "")
            .Replace("\"", "")
            .Replace("'", "");

        return sanitized;
    }

    public string? SanitizeUrl(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        var trimmed = input.Trim();

        // Check if URL is valid and uses safe protocol
        if (!UrlRegex.IsMatch(trimmed))
        {
            _logger.LogWarning("Invalid URL format: {Url}", input);
            return null;
        }

        // Ensure only http/https protocols
        if (!trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("URL with non-HTTP protocol rejected: {Url}", input);
            return null;
        }

        // Remove javascript: and other dangerous protocols
        var sanitized = Regex.Replace(trimmed, @"javascript:", "", RegexOptions.IgnoreCase);
        sanitized = Regex.Replace(sanitized, @"data:", "", RegexOptions.IgnoreCase);
        sanitized = Regex.Replace(sanitized, @"vbscript:", "", RegexOptions.IgnoreCase);

        return sanitized;
    }

    public string RemoveDangerousCharacters(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Remove control characters
        var sanitized = new StringBuilder();
        foreach (var c in input)
        {
            // Allow printable characters and common whitespace
            if (!char.IsControl(c) || c == '\n' || c == '\r' || c == '\t')
            {
                sanitized.Append(c);
            }
        }

        return sanitized.ToString();
    }

    public bool IsValidInput(string input, string pattern)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        try
        {
            var regex = new Regex(pattern, RegexOptions.Compiled);
            return regex.IsMatch(input);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating input with pattern {Pattern}", pattern);
            return false;
        }
    }
}
