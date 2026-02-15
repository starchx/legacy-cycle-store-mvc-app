using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography;
using System.Text;

namespace CycleStore.Web.Services.Security;

/// <summary>
/// Service for encrypting and protecting sensitive data
/// </summary>
public class DataProtectionService : IDataProtectionService
{
    private readonly IDataProtector _protector;
    private readonly ILogger<DataProtectionService> _logger;

    public DataProtectionService(
        IDataProtectionProvider dataProtectionProvider,
        ILogger<DataProtectionService> logger)
    {
        _protector = dataProtectionProvider.CreateProtector("CycleStore.SensitiveData");
        _logger = logger;
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            throw new ArgumentException("Plain text cannot be null or empty", nameof(plainText));
        }

        try
        {
            var encrypted = _protector.Protect(plainText);
            _logger.LogDebug("Data encrypted successfully");
            return encrypted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error encrypting data");
            throw;
        }
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
        {
            throw new ArgumentException("Cipher text cannot be null or empty", nameof(cipherText));
        }

        try
        {
            var decrypted = _protector.Unprotect(cipherText);
            _logger.LogDebug("Data decrypted successfully");
            return decrypted;
        }
        catch (CryptographicException ex)
        {
            _logger.LogError(ex, "Error decrypting data - data may be corrupted or tampered with");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error decrypting data");
            throw;
        }
    }

    public string Hash(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            throw new ArgumentException("Input cannot be null or empty", nameof(input));
        }

        try
        {
            // Use HMACSHA256 for secure hashing
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes("CycleStore-HashKey-ChangeInProduction"));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error hashing data");
            throw;
        }
    }

    public bool VerifyHash(string input, string hash)
    {
        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(hash))
        {
            return false;
        }

        try
        {
            var inputHash = Hash(input);
            return string.Equals(inputHash, hash, StringComparison.Ordinal);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying hash");
            return false;
        }
    }

    public string GenerateSecureRandom(int length)
    {
        if (length <= 0)
        {
            throw new ArgumentException("Length must be greater than 0", nameof(length));
        }

        try
        {
            // Generate cryptographically secure random bytes
            var bytes = new byte[length];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);

            // Convert to base64 and trim to desired length
            var base64 = Convert.ToBase64String(bytes)
                .Replace("+", "")
                .Replace("/", "")
                .Replace("=", "");

            return base64.Substring(0, Math.Min(length, base64.Length));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating secure random string");
            throw;
        }
    }
}
