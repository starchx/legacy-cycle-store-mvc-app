using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for Azure Key Vault integration for secrets management
/// </summary>
public static class KeyVaultConfiguration
{
    /// <summary>
    /// Configures Azure Key Vault as a configuration provider
    /// </summary>
    public static IConfigurationBuilder AddAzureKeyVaultConfiguration(
        this IConfigurationBuilder configurationBuilder,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        // Only use Key Vault in non-development environments
        if (environment.IsDevelopment())
        {
            // In development, use User Secrets or appsettings
            return configurationBuilder;
        }

        var keyVaultUri = configuration["AzureKeyVault:VaultUri"];

        if (string.IsNullOrEmpty(keyVaultUri))
        {
            // Key Vault not configured, skip
            return configurationBuilder;
        }

        try
        {
            // Use DefaultAzureCredential which supports multiple authentication methods:
            // - Managed Identity (for Azure resources)
            // - Visual Studio authentication
            // - Azure CLI authentication
            // - Environment variables
            var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
            {
                ExcludeSharedTokenCacheCredential = true,
                ExcludeVisualStudioCodeCredential = true
            });

            var secretClient = new SecretClient(new Uri(keyVaultUri), credential);

            // Add Key Vault as a configuration source
            // Secret names with -- will be converted to : for nested configuration
            // Example: ConnectionStrings--DefaultConnection in Key Vault -> ConnectionStrings:DefaultConnection
            configurationBuilder.AddAzureKeyVault(secretClient, new KeyVaultSecretManager());

            Console.WriteLine($"Azure Key Vault configured successfully: {keyVaultUri}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to configure Azure Key Vault: {ex.Message}");
            // Don't throw - allow app to start with other configuration sources
        }

        return configurationBuilder;
    }

    /// <summary>
    /// Validates that critical secrets are configured
    /// </summary>
    public static void ValidateCriticalSecrets(IConfiguration configuration, IWebHostEnvironment environment)
    {
        if (environment.IsDevelopment())
        {
            // Skip validation in development
            return;
        }

        var criticalSecrets = new[]
        {
            "ConnectionStrings:DefaultConnection",
            "JwtSettings:SecretKey",
            "ApplicationInsights:ConnectionString"
        };

        var missingSecrets = new List<string>();

        foreach (var secret in criticalSecrets)
        {
            var value = configuration[secret];
            if (string.IsNullOrEmpty(value) || value.Contains("#{") || value.Contains("#}"))
            {
                missingSecrets.Add(secret);
            }
        }

        if (missingSecrets.Any())
        {
            throw new InvalidOperationException(
                $"Critical secrets are missing or not properly configured: {string.Join(", ", missingSecrets)}. " +
                "Ensure secrets are configured in Azure Key Vault or environment variables.");
        }
    }
}

/// <summary>
/// Custom Key Vault secret manager for handling secret naming conventions
/// </summary>
public class CustomKeyVaultSecretManager : KeyVaultSecretManager
{
    // Prefix to filter which secrets to load (optional)
    private const string SecretPrefix = "CycleStore-";

    public override bool Load(SecretProperties properties)
    {
        // Only load secrets with our prefix (or all if prefix is not used)
        // return properties.Name.StartsWith(SecretPrefix);

        // For now, load all secrets
        return base.Load(properties);
    }

    public override string GetKey(KeyVaultSecret secret)
    {
        // Remove prefix if present
        var key = secret.Name;

        if (key.StartsWith(SecretPrefix))
        {
            key = key.Substring(SecretPrefix.Length);
        }

        // Replace -- with : for nested configuration
        // Azure Key Vault doesn't allow : in secret names
        return key.Replace("--", ":");
    }
}
