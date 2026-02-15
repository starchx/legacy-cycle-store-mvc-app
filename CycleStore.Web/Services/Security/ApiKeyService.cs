using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;

namespace CycleStore.Web.Services.Security;

/// <summary>
/// Service for API key validation and management
/// </summary>
public class ApiKeyService : IApiKeyService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyService> _logger;
    private readonly IMemoryCache _cache;

    // In production, this should be stored in a database or secure configuration
    // This is a simplified in-memory implementation for demonstration
    private static readonly Dictionary<string, ApiKeyInfo> ValidApiKeys = new()
    {
        // Example API keys - in production, these should be in a secure data store
        // Format: API key -> Client information
    };

    public ApiKeyService(
        IConfiguration configuration,
        ILogger<ApiKeyService> logger,
        IMemoryCache cache)
    {
        _configuration = configuration;
        _logger = logger;
        _cache = cache;

        // Load API keys from configuration (for development/testing only)
        LoadApiKeysFromConfiguration();
    }

    public async Task<(bool IsValid, string? ClientId)> ValidateApiKeyAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return (false, null);
        }

        // Check cache first for performance
        var cacheKey = $"apikey:{apiKey}";
        if (_cache.TryGetValue<ApiKeyInfo>(cacheKey, out var cachedInfo))
        {
            if (cachedInfo.IsActive && cachedInfo.ExpiresAt > DateTime.UtcNow)
            {
                _logger.LogDebug("API key validated from cache for client {ClientId}", cachedInfo.ClientId);
                return (true, cachedInfo.ClientId);
            }
        }

        // Validate against stored keys
        if (ValidApiKeys.TryGetValue(apiKey, out var keyInfo))
        {
            if (!keyInfo.IsActive)
            {
                _logger.LogWarning("Inactive API key used: {ClientId}", keyInfo.ClientId);
                return (false, null);
            }

            if (keyInfo.ExpiresAt <= DateTime.UtcNow)
            {
                _logger.LogWarning("Expired API key used: {ClientId}", keyInfo.ClientId);
                return (false, null);
            }

            // Cache the valid key for 5 minutes
            _cache.Set(cacheKey, keyInfo, TimeSpan.FromMinutes(5));

            _logger.LogInformation("API key validated for client {ClientId}", keyInfo.ClientId);
            return (true, keyInfo.ClientId);
        }

        _logger.LogWarning("Invalid API key attempted");
        return (false, null);
    }

    public string GenerateApiKey()
    {
        // Generate a cryptographically secure API key
        // Format: prefix_randompart
        const string prefix = "csapi"; // CycleStore API
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);

        var randomPart = Convert.ToBase64String(randomBytes)
            .Replace("+", "")
            .Replace("/", "")
            .Replace("=", "")
            .Substring(0, 32);

        var apiKey = $"{prefix}_{randomPart}";

        _logger.LogInformation("New API key generated");

        return apiKey;
    }

    public async Task<bool> HasPermissionAsync(string clientId, string permission)
    {
        // Find the API key for this client
        var keyInfo = ValidApiKeys.Values.FirstOrDefault(k => k.ClientId == clientId);

        if (keyInfo == null)
        {
            return false;
        }

        // Check if the client has the required permission
        var hasPermission = keyInfo.Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

        _logger.LogDebug("Permission check for client {ClientId}, permission {Permission}: {Result}",
            clientId, permission, hasPermission);

        return await Task.FromResult(hasPermission);
    }

    private void LoadApiKeysFromConfiguration()
    {
        // In production, load from a secure data store (database, Key Vault, etc.)
        // This is a simplified example for demonstration purposes

        var apiKeysSection = _configuration.GetSection("ApiKeys");
        if (!apiKeysSection.Exists())
        {
            _logger.LogInformation("No API keys configured in appsettings");
            return;
        }

        var keys = apiKeysSection.GetChildren();
        foreach (var keyConfig in keys)
        {
            var apiKey = keyConfig["Key"];
            var clientId = keyConfig["ClientId"];
            var isActive = keyConfig.GetValue<bool>("IsActive", true);
            var expiresAt = keyConfig.GetValue<DateTime?>("ExpiresAt") ?? DateTime.UtcNow.AddYears(1);
            var permissions = keyConfig.GetSection("Permissions").Get<string[]>() ?? Array.Empty<string>();

            if (!string.IsNullOrEmpty(apiKey) && !string.IsNullOrEmpty(clientId))
            {
                ValidApiKeys[apiKey] = new ApiKeyInfo
                {
                    ClientId = clientId,
                    IsActive = isActive,
                    ExpiresAt = expiresAt,
                    Permissions = permissions.ToList()
                };

                _logger.LogInformation("Loaded API key for client {ClientId}", clientId);
            }
        }
    }
}

/// <summary>
/// Information about an API key
/// </summary>
public class ApiKeyInfo
{
    public string ClientId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime ExpiresAt { get; set; }
    public List<string> Permissions { get; set; } = new();
}
