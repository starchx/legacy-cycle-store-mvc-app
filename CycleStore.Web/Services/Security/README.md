# Security Services

This directory contains security-related services for the CycleStore application.

## Overview

The security services provide authentication, authorization, encryption, and input sanitization capabilities to protect the application and user data.

## Services

### 1. JWT Token Service (`IJwtTokenService`, `JwtTokenService`)

Handles JWT (JSON Web Token) generation and validation for authentication.

**Features:**
- Secure token generation with HMAC-SHA256
- Token validation with issuer, audience, and expiration checks
- Refresh token generation
- User ID extraction from tokens
- Token expiration checking

**Usage:**
```csharp
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _tokenService;

    public AuthController(IJwtTokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        // Validate user credentials...

        var token = _tokenService.GenerateAccessToken(
            userId: user.Id,
            username: user.Username,
            email: user.Email,
            roles: user.Roles,
            additionalClaims: new[] { new Claim("custom", "value") }
        );

        var refreshToken = _tokenService.GenerateRefreshToken();

        return Ok(new { token, refreshToken });
    }
}
```

### 2. API Key Service (`IApiKeyService`, `ApiKeyService`)

Manages API key authentication for external service integrations.

**Features:**
- API key validation with caching
- Secure API key generation
- Permission-based access control
- Expiration management

**Usage:**
```csharp
public class ExternalApiController : ControllerBase
{
    private readonly IApiKeyService _apiKeyService;

    public ExternalApiController(IApiKeyService apiKeyService)
    {
        _apiKeyService = apiKeyService;
    }

    [HttpGet("data")]
    public async Task<IActionResult> GetData()
    {
        // API key validation happens in middleware
        var clientId = User.FindFirst("client_id")?.Value;

        if (!await _apiKeyService.HasPermissionAsync(clientId, "read"))
        {
            return Forbid();
        }

        return Ok(data);
    }
}
```

**Generating API Keys:**
```csharp
var apiKey = _apiKeyService.GenerateApiKey();
// Returns: csapi_<random32chars>
```

### 3. Input Sanitization Service (`IInputSanitizationService`, `InputSanitizationService`)

Sanitizes and validates user input to prevent injection attacks.

**Features:**
- HTML sanitization (XSS prevention)
- SQL input validation
- File path sanitization (path traversal prevention)
- Email validation
- URL validation
- Dangerous character removal

**Usage:**
```csharp
public class ProductController : ControllerBase
{
    private readonly IInputSanitizationService _sanitizer;

    public ProductController(IInputSanitizationService sanitizer)
    {
        _sanitizer = sanitizer;
    }

    [HttpPost]
    public IActionResult CreateProduct(ProductRequest request)
    {
        // Sanitize HTML content
        request.Description = _sanitizer.SanitizeHtml(request.Description);

        // Validate email
        var email = _sanitizer.SanitizeEmail(request.ContactEmail);
        if (email == null)
        {
            return BadRequest("Invalid email format");
        }

        // Sanitize file path
        request.ImagePath = _sanitizer.SanitizeFilePath(request.ImagePath);

        // Create product...
        return Ok();
    }
}
```

### 4. Data Protection Service (`IDataProtectionService`, `DataProtectionService`)

Encrypts and decrypts sensitive data using ASP.NET Core Data Protection.

**Features:**
- Symmetric encryption for sensitive data
- Secure hashing (HMAC-SHA256)
- Hash verification
- Cryptographically secure random generation

**Usage:**
```csharp
public class UserService
{
    private readonly IDataProtectionService _protector;

    public UserService(IDataProtectionService protector)
    {
        _protector = protector;
    }

    public void StoreSecureData(string userId, string sensitiveData)
    {
        // Encrypt before storing
        var encrypted = _protector.Encrypt(sensitiveData);

        // Store encrypted data in database
        _repository.SaveEncryptedData(userId, encrypted);
    }

    public string RetrieveSecureData(string userId)
    {
        // Retrieve encrypted data
        var encrypted = _repository.GetEncryptedData(userId);

        // Decrypt before using
        return _protector.Decrypt(encrypted);
    }

    public string GenerateSecureToken()
    {
        // Generate cryptographically secure random string
        return _protector.GenerateSecureRandom(32);
    }
}
```

## Configuration

### JWT Settings (appsettings.json)

```json
{
  "JwtSettings": {
    "SecretKey": "#{JwtSecretKey}#",
    "Issuer": "https://api.cyclestore.com",
    "Audience": "https://cyclestore.com",
    "ExpirationMinutes": 30,
    "RefreshTokenExpirationDays": 7,
    "RequireHttps": true,
    "ValidateLifetime": true,
    "ValidateIssuer": true,
    "ValidateAudience": true
  }
}
```

### API Keys Configuration

```json
{
  "ApiKeys": {
    "ClientName": {
      "Key": "csapi_<generated_key>",
      "ClientId": "unique-client-id",
      "IsActive": true,
      "ExpiresAt": "2025-12-31T23:59:59Z",
      "Permissions": ["read", "write", "delete"]
    }
  }
}
```

### Security Settings

```json
{
  "Security": {
    "EnforceHttps": true,
    "RequireSecureCookies": true,
    "EnableAntiForgery": true,
    "EnableApiKeyAuthentication": true,
    "MaxLoginAttempts": 5,
    "LockoutDurationMinutes": 30
  }
}
```

## Best Practices

### 1. Always Use Parameterized Queries

Never concatenate user input into SQL queries. Use parameterized queries or ORM:

```csharp
// BAD - SQL Injection vulnerability
var sql = $"SELECT * FROM Users WHERE Username = '{username}'";

// GOOD - Parameterized query
var sql = "SELECT * FROM Users WHERE Username = @Username";
```

### 2. Validate and Sanitize All Input

```csharp
// Always sanitize user input
var sanitizedInput = _sanitizer.SanitizeHtml(userInput);

// Validate format
if (!_sanitizer.IsValidInput(input, @"^[a-zA-Z0-9]+$"))
{
    return BadRequest("Invalid input format");
}
```

### 3. Use HTTPS Everywhere

```csharp
// Enforce HTTPS in production
services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
    options.HttpsPort = 443;
});
```

### 4. Implement Proper Authorization

```csharp
[Authorize(Policy = "RequireAdministratorRole")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteProduct(int id)
{
    // Additional authorization checks
    if (!await _authService.CanDeleteProduct(User, id))
    {
        return Forbid();
    }

    // Delete product...
}
```

### 5. Never Log Sensitive Data

```csharp
// BAD - Logs sensitive data
_logger.LogInformation("User {Username} logged in with password {Password}",
    username, password);

// GOOD - Logs only necessary information
_logger.LogInformation("User {Username} logged in successfully", username);
```

### 6. Use Secure Random Generation

```csharp
// BAD - Not cryptographically secure
var token = new Random().Next().ToString();

// GOOD - Cryptographically secure
var token = _protector.GenerateSecureRandom(32);
```

## Testing

Example unit tests for security services:

```csharp
[Fact]
public void JwtTokenService_GenerateToken_ReturnsValidToken()
{
    // Arrange
    var tokenService = new JwtTokenService(_configuration, _logger);

    // Act
    var token = tokenService.GenerateAccessToken(
        "user123", "testuser", "test@example.com", new[] { "User" });

    // Assert
    Assert.NotNull(token);
    var principal = tokenService.ValidateToken(token);
    Assert.NotNull(principal);
}

[Theory]
[InlineData("<script>alert('xss')</script>", "")]
[InlineData("Normal text", "Normal text")]
public void InputSanitizer_SanitizeHtml_RemovesDangerousContent(
    string input, string expected)
{
    // Arrange
    var sanitizer = new InputSanitizationService(_logger);

    // Act
    var result = sanitizer.SanitizeHtml(input);

    // Assert
    Assert.DoesNotContain("<script>", result);
}
```

## Troubleshooting

### JWT Token Validation Fails

**Issue**: Token validation returns null or throws exception

**Solutions:**
1. Check secret key matches between generation and validation
2. Verify issuer and audience are correct
3. Ensure token hasn't expired (check server time)
4. Validate token format (should have 3 parts separated by dots)

### API Key Authentication Not Working

**Issue**: API key authentication fails or returns 401

**Solutions:**
1. Verify API key is in correct format: `csapi_<random32chars>`
2. Check API key is active and not expired
3. Ensure `X-API-Key` header is included in request
4. Verify path is in protected paths list

### Data Protection Encryption Errors

**Issue**: Cannot decrypt data

**Solutions:**
1. Ensure Data Protection keys are persisted
2. Check application name is consistent
3. In production, use Azure Key Vault for key storage
4. Don't delete `DataProtectionKeys` directory

## Security Considerations

1. **Key Storage**: Never store secrets in code or configuration files
2. **HTTPS Only**: Always use HTTPS in production
3. **Regular Updates**: Keep dependencies updated for security patches
4. **Audit Logging**: Log all security events for monitoring
5. **Rate Limiting**: Implement rate limiting to prevent abuse
6. **Input Validation**: Validate all user input at multiple layers
7. **Least Privilege**: Grant minimal necessary permissions

## Additional Resources

- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security/)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [Data Protection in ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/security/data-protection/)
