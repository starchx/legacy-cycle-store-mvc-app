# Security Policy

## Overview

This document outlines the security practices, policies, and procedures for the CycleStore application. We take security seriously and implement industry best practices to protect our users and their data.

## Supported Versions

We provide security updates for the following versions:

| Version | Supported          |
| ------- | ------------------ |
| 1.x.x   | :white_check_mark: |
| < 1.0   | :x:                |

## Security Features

### 1. Authentication & Authorization

#### JWT Bearer Authentication
- **Token Generation**: Uses cryptographically secure token generation with HMAC-SHA256 algorithm
- **Token Validation**: Validates issuer, audience, signature, and expiration
- **Token Expiration**: Access tokens expire in 30-60 minutes (configurable)
- **Refresh Tokens**: Secure refresh token mechanism with 7-day expiration
- **Clock Skew**: 5-minute tolerance for time synchronization issues

#### ASP.NET Core Identity
- **Strong Password Policy**:
  - Minimum 12 characters
  - Requires uppercase, lowercase, digits, and special characters
  - At least 4 unique characters
- **Account Lockout**: 5 failed attempts trigger 30-minute lockout
- **Email Confirmation**: Required for account activation
- **Password Hashing**: PBKDF2 with HMAC-SHA512, 100,000 iterations

#### API Key Authentication
- **External Services**: API key authentication for integration endpoints
- **Format**: `csapi_<random32chars>` format for easy identification
- **Validation**: Cached validation for performance
- **Permissions**: Granular permission system per API key
- **Expiration**: Configurable expiration dates

### 2. Transport Security

#### HTTPS Enforcement
- **HTTPS Redirection**: All HTTP requests redirected to HTTPS
- **HSTS (HTTP Strict Transport Security)**:
  - Max age: 1 year (31,536,000 seconds)
  - Includes subdomains
  - Preload enabled
- **TLS 1.2+**: Minimum TLS version enforced

### 3. Security Headers

The application implements comprehensive security headers:

- **X-Content-Type-Options**: `nosniff` - Prevents MIME type sniffing
- **X-Frame-Options**: `DENY` - Prevents clickjacking attacks
- **X-XSS-Protection**: `1; mode=block` - Enables XSS filter in older browsers
- **Referrer-Policy**: `strict-origin-when-cross-origin` - Controls referrer information
- **Permissions-Policy**: Disables unnecessary browser features
- **Content-Security-Policy (CSP)**:
  - Development: Permissive for local development
  - Production: Strict policy to prevent XSS and data injection

### 4. CORS (Cross-Origin Resource Sharing)

- **Development**: Permissive for localhost
- **Production**: Strict whitelist of allowed origins
- **No Wildcards**: Never uses `*` in production
- **Credentials**: Allowed only for whitelisted origins
- **Preflight Caching**: 10-minute cache for OPTIONS requests

### 5. Rate Limiting

Protects against brute-force and DDoS attacks:

- **Global Rate Limit**: 500-1000 requests/minute per IP
- **API Endpoints**: 100 requests/minute per IP
- **Authentication Endpoints**: 5 requests/15 minutes per IP
- **Response**: Returns 429 (Too Many Requests) with Retry-After header

### 6. Input Validation & Sanitization

#### Input Sanitization Service
- **HTML Sanitization**: Removes dangerous tags and attributes
- **SQL Injection Prevention**: Parameterized queries + input validation
- **XSS Prevention**: HTML encoding and script removal
- **Path Traversal Prevention**: Sanitizes file paths
- **URL Validation**: Ensures safe protocols (http/https only)
- **Email Validation**: RFC-compliant email validation

#### Anti-Forgery Protection
- **CSRF Tokens**: Required for state-changing operations (POST, PUT, DELETE, PATCH)
- **Header Name**: `X-CSRF-TOKEN`
- **Cookie Settings**: HttpOnly, Secure, SameSite=Strict
- **API Exemption**: JWT-authenticated API endpoints exempt

### 7. Data Protection

#### Encryption at Rest
- **ASP.NET Core Data Protection**: Built-in encryption for sensitive data
- **Key Storage**: File system (development), Azure Key Vault (production)
- **Algorithm**: AES-256 encryption

#### Encryption in Transit
- **TLS 1.2+**: All data transmitted over secure connections
- **Certificate Validation**: Strict certificate validation

#### Sensitive Data Handling
- **PII Protection**: Personal data encrypted at rest
- **Secrets Management**: No secrets in code or config files
- **Password Storage**: Securely hashed with PBKDF2 (100,000 iterations)

### 8. Secrets Management

#### Azure Key Vault Integration
- **Production**: All secrets stored in Azure Key Vault
- **Authentication**: Managed Identity or Azure AD authentication
- **Secret Rotation**: Supports automatic secret rotation
- **Access Policies**: Role-based access control

#### Development Secrets
- **User Secrets**: ASP.NET Core User Secrets for development
- **Environment Variables**: Alternative for local configuration
- **Never Commit**: .gitignore prevents accidental commits

### 9. Audit Logging

- **Security Events**: All authentication and authorization events logged
- **Sensitive Operations**: Product, order, customer modifications logged
- **IP Address Tracking**: Client IP addresses recorded
- **Correlation IDs**: Request tracking across services
- **Log Retention**: 90 days minimum

### 10. Cookie Security

All cookies configured with secure settings:

- **HttpOnly**: `true` - Prevents JavaScript access
- **Secure**: `true` - HTTPS only
- **SameSite**: `Strict` - CSRF protection
- **Expiration**: Appropriate timeouts per cookie type
- **Path**: Limited to necessary paths

## Reporting a Vulnerability

We take security vulnerabilities seriously. If you discover a security issue, please follow these steps:

### How to Report

1. **DO NOT** create a public GitHub issue for security vulnerabilities
2. Email security reports to: **security@cyclestore.com**
3. Include detailed information:
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if any)

### Response Timeline

- **Initial Response**: Within 48 hours
- **Validation**: Within 1 week
- **Fix Timeline**: Critical issues within 2 weeks, others within 30 days
- **Disclosure**: Coordinated disclosure after fix is released

### Scope

In-scope vulnerabilities:
- Authentication bypass
- Authorization flaws
- SQL injection
- Cross-site scripting (XSS)
- Cross-site request forgery (CSRF)
- Remote code execution
- Data leakage
- Cryptographic vulnerabilities

Out of scope:
- Social engineering attacks
- Physical attacks
- DoS/DDoS with no demonstrable impact
- Issues in third-party dependencies (report to maintainers)

## Security Best Practices for Developers

### Code Review Checklist

- [ ] No secrets in code or configuration files
- [ ] All user input validated and sanitized
- [ ] Parameterized queries used (no string concatenation)
- [ ] Appropriate authorization checks on all endpoints
- [ ] Sensitive data encrypted at rest and in transit
- [ ] Security headers implemented
- [ ] HTTPS enforced
- [ ] Error messages don't leak sensitive information
- [ ] Logging doesn't include PII or secrets
- [ ] Dependencies up to date with security patches

### Configuration Management

1. **Never commit secrets**: Use Azure Key Vault or User Secrets
2. **Environment-specific settings**: Separate configs for dev/staging/production
3. **Least privilege**: Database connections with minimal permissions
4. **Regular updates**: Keep dependencies and frameworks updated
5. **Security scanning**: Run OWASP Dependency Check in CI/CD

### Database Security

- **Parameterized Queries**: Always use parameterized queries or ORM
- **Least Privilege**: Separate read/write database users
- **Connection Strings**: Encrypted and stored in Key Vault
- **Audit Trail**: Track all data modifications
- **Backups**: Encrypted backups with secure storage

### API Security

- **Authentication Required**: All endpoints require authentication (except public endpoints)
- **Authorization Checks**: Verify user permissions for each action
- **Rate Limiting**: Protect against abuse
- **Input Validation**: Validate all request data
- **Output Encoding**: Prevent XSS in responses
- **CORS**: Strict origin validation

## Security Testing

### Automated Testing

- **Static Analysis**: SonarQube, Semgrep
- **Dependency Scanning**: OWASP Dependency Check, Snyk
- **Secret Scanning**: GitGuardian, TruffleHog
- **Container Scanning**: Trivy, Clair

### Manual Testing

- **Penetration Testing**: Annual third-party pen tests
- **Code Review**: Security-focused code reviews
- **Threat Modeling**: Regular threat modeling exercises

## Compliance

### Standards

- **OWASP Top 10**: Protection against all OWASP Top 10 vulnerabilities
- **CWE/SANS Top 25**: Mitigation of common weaknesses
- **GDPR**: Data protection compliance for EU users
- **PCI DSS**: Payment card industry standards (if handling payments)

### Data Privacy

- **Data Minimization**: Collect only necessary data
- **Purpose Limitation**: Use data only for stated purposes
- **Right to Erasure**: Support for data deletion requests
- **Data Portability**: Export user data in standard format
- **Consent Management**: Clear consent for data processing

## Security Contacts

- **Security Team**: security@cyclestore.com
- **Privacy Officer**: privacy@cyclestore.com
- **Incident Response**: incident@cyclestore.com

## Additional Resources

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [CWE Top 25](https://cwe.mitre.org/top25/)
- [ASP.NET Core Security Best Practices](https://docs.microsoft.com/en-us/aspnet/core/security/)
- [Azure Security Best Practices](https://docs.microsoft.com/en-us/azure/security/)

## Version History

| Version | Date       | Changes                                      |
|---------|------------|----------------------------------------------|
| 1.0     | 2024-02-16 | Initial security policy and implementation   |

---

**Last Updated**: February 16, 2024

**Next Review Date**: May 16, 2024 (Quarterly review)
