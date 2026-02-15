using System.Security.Claims;

namespace CycleStore.Web.Services.Security;

/// <summary>
/// Interface for JWT token generation and validation
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generates a JWT access token for the specified user
    /// </summary>
    string GenerateAccessToken(string userId, string username, string email, IEnumerable<string> roles, IEnumerable<Claim>? additionalClaims = null);

    /// <summary>
    /// Generates a refresh token
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Validates a JWT token and returns the claims principal
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// Gets the user ID from a JWT token
    /// </summary>
    string? GetUserIdFromToken(string token);

    /// <summary>
    /// Checks if a token has expired
    /// </summary>
    bool IsTokenExpired(string token);
}
