namespace CycleStore.Web.Services.Security;

/// <summary>
/// Interface for encrypting and decrypting sensitive data
/// </summary>
public interface IDataProtectionService
{
    /// <summary>
    /// Encrypts sensitive data
    /// </summary>
    string Encrypt(string plainText);

    /// <summary>
    /// Decrypts encrypted data
    /// </summary>
    string Decrypt(string cipherText);

    /// <summary>
    /// Creates a secure hash of data (one-way, for passwords)
    /// </summary>
    string Hash(string input);

    /// <summary>
    /// Verifies a hash against plain text
    /// </summary>
    bool VerifyHash(string input, string hash);

    /// <summary>
    /// Generates a cryptographically secure random string
    /// </summary>
    string GenerateSecureRandom(int length);
}
