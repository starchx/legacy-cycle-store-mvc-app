using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for ASP.NET Core Identity with strong security policies
/// </summary>
public static class IdentityConfiguration
{
    /// <summary>
    /// Configures ASP.NET Core Identity with strong password and lockout policies
    /// </summary>
    public static IServiceCollection ConfigureIdentity(this IServiceCollection services)
    {
        // Configure Identity options
        services.Configure<IdentityOptions>(options =>
        {
            // Password settings - Strong password policy
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 12; // Minimum 12 characters
            options.Password.RequiredUniqueChars = 4; // At least 4 unique characters

            // Lockout settings - Protect against brute force attacks
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings - Email/Username requirements
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

            // Sign-in settings - Require confirmed email
            options.SignIn.RequireConfirmedEmail = true;
            options.SignIn.RequireConfirmedAccount = true;
            options.SignIn.RequireConfirmedPhoneNumber = false; // Optional: enable for 2FA via SMS

            // Token settings
            options.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
            options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
            options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;
        });

        // Configure cookie settings for Identity
        services.ConfigureApplicationCookie(options =>
        {
            // Cookie settings
            options.Cookie.Name = "CycleStore.Auth";
            options.Cookie.HttpOnly = true; // Prevent JavaScript access
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Require HTTPS
            options.Cookie.SameSite = SameSiteMode.Strict; // CSRF protection
            options.Cookie.IsEssential = true;
            options.Cookie.MaxAge = TimeSpan.FromHours(24);

            // Path settings
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ReturnUrlParameter = "returnUrl";

            // Session settings
            options.ExpireTimeSpan = TimeSpan.FromHours(24);
            options.SlidingExpiration = true; // Extend session on activity

            // Events
            options.Events.OnRedirectToLogin = context =>
            {
                // For API requests, return 401 instead of redirect
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                // For API requests, return 403 instead of redirect
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                }
                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };
        });

        // Configure external authentication cookie
        services.ConfigureExternalCookie(options =>
        {
            options.Cookie.Name = "CycleStore.External";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.IsEssential = true;
            options.ExpireTimeSpan = TimeSpan.FromMinutes(15); // Short-lived for external auth
        });

        // Note: Two-factor authentication cookie configuration requires AddIdentity<>()
        // Uncomment when Identity is fully integrated:
        // services.ConfigureTwoFactorRememberMeCookie(options =>
        // {
        //     options.Cookie.Name = "CycleStore.TwoFactor";
        //     options.Cookie.HttpOnly = true;
        //     options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        //     options.Cookie.SameSite = SameSiteMode.Strict;
        //     options.Cookie.IsEssential = true;
        //     options.ExpireTimeSpan = TimeSpan.FromDays(30);
        // });

        return services;
    }

    /// <summary>
    /// Configures password hasher with strong settings
    /// </summary>
    public static IServiceCollection ConfigurePasswordHasher(this IServiceCollection services)
    {
        services.Configure<PasswordHasherOptions>(options =>
        {
            // Use Identity V3 with PBKDF2 with HMAC-SHA512, 128-bit salt, 256-bit subkey
            options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3;
            options.IterationCount = 100000; // Increase iterations for stronger hashing (default is 10000)
        });

        return services;
    }

    /// <summary>
    /// Configures data protection for secure key storage
    /// </summary>
    public static IServiceCollection ConfigureDataProtection(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var keysDirectory = new DirectoryInfo(Path.Combine(environment.ContentRootPath, "DataProtectionKeys"));
        if (!keysDirectory.Exists)
        {
            keysDirectory.Create();
        }

        var dataProtectionBuilder = services.AddDataProtection()
            .PersistKeysToFileSystem(keysDirectory);

        // In production, use a more secure key storage mechanism
        if (!environment.IsDevelopment())
        {
            // Option 1: Azure Key Vault (recommended for production)
            // Note: For full Azure Key Vault integration, install:
            // - Azure.Extensions.AspNetCore.DataProtection.Blobs
            // - Azure.Extensions.AspNetCore.DataProtection.Keys
            // Then configure:
            // dataProtectionBuilder.PersistKeysToAzureBlobStorage(connectionString, containerName, blobName)
            //                      .ProtectKeysWithAzureKeyVault(keyIdentifier, credential);

            // Option 2: Certificate-based protection (alternative for production)
            // var certThumbprint = configuration["DataProtection:CertificateThumbprint"];
            // if (!string.IsNullOrEmpty(certThumbprint))
            // {
            //     var certificate = GetCertificate(certThumbprint);
            //     dataProtectionBuilder.ProtectKeysWithCertificate(certificate);
            // }
        }

        return services;
    }
}
