namespace CycleStore.Web.Services.Security;

/// <summary>
/// Interface for API key validation and management
/// </summary>
public interface IApiKeyService
{
    /// <summary>
    /// Validates an API key and returns the client identifier if valid
    /// </summary>
    Task<(bool IsValid, string? ClientId)> ValidateApiKeyAsync(string apiKey);

    /// <summary>
    /// Generates a new API key for a client
    /// </summary>
    string GenerateApiKey();

    /// <summary>
    /// Checks if a client has specific permissions
    /// </summary>
    Task<bool> HasPermissionAsync(string clientId, string permission);
}
