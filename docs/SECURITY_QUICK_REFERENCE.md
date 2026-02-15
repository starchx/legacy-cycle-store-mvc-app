# Security Quick Reference Guide

## Quick Links

- **Main Security Policy**: [SECURITY.md](../SECURITY.md)
- **Implementation Details**: [STEP17_SECURITY_IMPLEMENTATION.md](./STEP17_SECURITY_IMPLEMENTATION.md)
- **Security Services Guide**: [Services/Security/README.md](../CycleStore.Web/Services/Security/README.md)

## Files Created in Step 17

### Middleware
```
CycleStore.Web/Middleware/
├── SecurityHeadersMiddleware.cs       - Security headers (CSP, X-Frame-Options, etc.)
├── AntiForgeryMiddleware.cs           - CSRF protection
└── ApiKeyAuthenticationMiddleware.cs  - API key authentication
```

### Services
```
CycleStore.Web/Services/Security/
├── IJwtTokenService.cs                - JWT token interface
├── JwtTokenService.cs                 - JWT token generation & validation
├── IApiKeyService.cs                  - API key interface
├── ApiKeyService.cs                   - API key validation
├── IInputSanitizationService.cs       - Input sanitization interface
├── InputSanitizationService.cs        - XSS/SQL injection prevention
├── IDataProtectionService.cs          - Encryption interface
└── DataProtectionService.cs           - Data encryption & hashing
```

### Configuration
```
CycleStore.Web/Configuration/
├── IdentityConfiguration.cs           - Identity & password policies
└── KeyVaultConfiguration.cs           - Azure Key Vault integration
```

### Documentation
```
docs/
├── SECURITY.md                        - Security policy & practices
├── STEP17_SECURITY_IMPLEMENTATION.md  - Implementation summary
└── SECURITY_QUICK_REFERENCE.md        - This file
```

## Common Tasks

### 1. Generate JWT Token

```csharp
// Inject service
private readonly IJwtTokenService _tokenService;

// Generate token
var token = _tokenService.GenerateAccessToken(
    userId: "user123",
    username: "john.doe",
    email: "john@example.com",
    roles: new[] { "User", "Admin" },
    additionalClaims: new[] { new Claim("custom", "value") }
);
```

### 2. Validate API Key

```csharp
// API key is validated automatically by ApiKeyAuthenticationMiddleware
// Access client information from HttpContext
var clientId = User.FindFirst("client_id")?.Value;

// Check permissions
if (await _apiKeyService.HasPermissionAsync(clientId, "write"))
{
    // Allow operation
}
```

### 3. Sanitize User Input

```csharp
// Inject service
private readonly IInputSanitizationService _sanitizer;

// Sanitize HTML (prevents XSS)
var safeHtml = _sanitizer.SanitizeHtml(userInput);

// Validate email
var email = _sanitizer.SanitizeEmail(emailInput);
if (email == null)
{
    return BadRequest("Invalid email");
}

// Sanitize file path (prevents directory traversal)
var safePath = _sanitizer.SanitizeFilePath(uploadPath);
```

### 4. Encrypt Sensitive Data

```csharp
// Inject service
private readonly IDataProtectionService _protector;

// Encrypt
var encrypted = _protector.Encrypt(sensitiveData);

// Decrypt
var decrypted = _protector.Decrypt(encrypted);

// Hash (one-way, for passwords)
var hash = _protector.Hash(password);

// Verify hash
var isValid = _protector.VerifyHash(inputPassword, storedHash);
```

### 5. Add Security Headers to Response

Security headers are automatically added by `SecurityHeadersMiddleware`. No code changes needed.

### 6. Configure API Key

Add to `appsettings.json`:

```json
{
  "ApiKeys": {
    "ClientName": {
      "Key": "csapi_generated_key_here",
      "ClientId": "unique-client-id",
      "IsActive": true,
      "ExpiresAt": "2025-12-31T23:59:59Z",
      "Permissions": ["read", "write"]
    }
  }
}
```

### 7. Configure Azure Key Vault

```json
{
  "AzureKeyVault": {
    "VaultUri": "https://your-keyvault.vault.azure.net/"
  }
}
```

Secrets in Key Vault should use `--` instead of `:` for nested config:
- Secret name: `ConnectionStrings--DefaultConnection`
- Config key: `ConnectionStrings:DefaultConnection`

## Security Checklist for Developers

### Before Committing Code

- [ ] No secrets in code or config files
- [ ] All user input validated and sanitized
- [ ] Parameterized queries used (no string concatenation)
- [ ] Appropriate authorization checks on endpoints
- [ ] Sensitive data encrypted
- [ ] Error messages don't leak information
- [ ] No PII in logs

### Before Deploying to Production

- [ ] Azure Key Vault configured with all secrets
- [ ] HTTPS certificate installed and valid
- [ ] Security headers verified
- [ ] Rate limiting configured
- [ ] CORS origins whitelist configured
- [ ] Data protection keys persisted securely
- [ ] Security tests passed
- [ ] Vulnerability scan completed

## Security Headers Reference

All responses automatically include:

```http
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: accelerometer=(), camera=(), ...
Content-Security-Policy: default-src 'self'; ...
Strict-Transport-Security: max-age=31536000; includeSubDomains; preload
```

## Rate Limiting

Rate limits are automatically enforced:

- **Global**: 500-1000 requests/minute per IP
- **API**: 100 requests/minute per IP
- **Auth**: 5 requests/15 minutes per IP

Response when rate limited:
```http
HTTP/1.1 429 Too Many Requests
Retry-After: 60
```

## CORS Configuration

### Development
```
AllowedOrigins: *
AllowedMethods: *
AllowedHeaders: *
```

### Production
```
AllowedOrigins: [specific domains from config]
AllowedMethods: GET, POST, PUT, DELETE, PATCH, OPTIONS
AllowedHeaders: Content-Type, Authorization, Accept, X-Correlation-ID
AllowCredentials: true
```

## Authentication Endpoints

### JWT Authentication

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "SecurePassword123!"
}

Response:
{
  "token": "eyJhbGci...",
  "refreshToken": "abc123...",
  "expiresIn": 3600
}
```

Use token in subsequent requests:
```http
GET /api/products
Authorization: Bearer eyJhbGci...
```

### API Key Authentication

```http
GET /api/external/data
X-API-Key: csapi_your_key_here
```

## Common Security Issues and Solutions

### Issue: 401 Unauthorized

**Causes:**
1. JWT token expired
2. JWT token invalid or malformed
3. API key missing or invalid
4. No authentication provided

**Solutions:**
1. Refresh token or re-authenticate
2. Check token format and signing key
3. Verify API key is correct and active
4. Add Authorization header or X-API-Key header

### Issue: 403 Forbidden

**Causes:**
1. User lacks required role
2. User lacks required permission
3. API key lacks required permission

**Solutions:**
1. Check role requirements on endpoint
2. Verify user has necessary claims
3. Update API key permissions

### Issue: 429 Too Many Requests

**Causes:**
1. Exceeded rate limit

**Solutions:**
1. Wait for retry-after period
2. Implement exponential backoff
3. Request rate limit increase (if legitimate)

### Issue: 400 Bad Request - Anti-forgery token

**Causes:**
1. CSRF token missing
2. CSRF token invalid or expired

**Solutions:**
1. Include X-CSRF-TOKEN header
2. Refresh page to get new token
3. Use API with JWT authentication instead

## Contact

For security concerns or vulnerabilities:
- **Email**: security@cyclestore.com
- **Process**: See [SECURITY.md](../SECURITY.md) for responsible disclosure

## References

- OWASP Top 10: https://owasp.org/www-project-top-ten/
- ASP.NET Core Security: https://docs.microsoft.com/en-us/aspnet/core/security/
- JWT Best Practices: https://tools.ietf.org/html/rfc8725
- CSP Guide: https://content-security-policy.com/

---

**Last Updated**: February 16, 2024
