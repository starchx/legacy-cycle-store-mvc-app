using CycleStore.Application;
using CycleStore.Infrastructure;
using CycleStore.Web.Configuration;
using CycleStore.Web.Extensions;
using CycleStore.Web.Middleware;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

// Configure Serilog from appsettings.json
var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>(optional: true)
    .Build();

// Add Azure Key Vault for secrets management in non-development environments
if (environmentName != "Development")
{
    try
    {
        var keyVaultUri = configuration["AzureKeyVault:VaultUri"];
        if (!string.IsNullOrEmpty(keyVaultUri))
        {
            // Note: Azure Key Vault integration will be configured in builder
            Log.Information("Azure Key Vault will be configured for secrets management");
        }
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Azure Key Vault configuration failed, using existing configuration sources");
    }
}

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProcessId()
    .Enrich.WithProcessName()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProperty("Application", "CycleStore")
    .CreateLogger();

try
{
    Log.Information("Starting CycleStore Web Application");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog from configuration
    builder.Host.UseSerilog();

    // Add Application Insights telemetry
    var appInsightsConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
    if (!string.IsNullOrEmpty(appInsightsConnectionString))
    {
        builder.Services.AddApplicationInsightsTelemetry(options =>
        {
            options.ConnectionString = appInsightsConnectionString;
            options.EnableAdaptiveSampling = builder.Configuration.GetValue<bool>("ApplicationInsights:EnableAdaptiveSampling", true);
            options.EnablePerformanceCounterCollectionModule = builder.Configuration.GetValue<bool>("ApplicationInsights:EnablePerformanceCounterCollectionModule", true);
            options.EnableDependencyTrackingTelemetryModule = builder.Configuration.GetValue<bool>("ApplicationInsights:EnableDependencyTrackingTelemetryModule", true);
            options.EnableRequestTrackingTelemetryModule = builder.Configuration.GetValue<bool>("ApplicationInsights:EnableRequestTrackingTelemetryModule", true);
            options.EnableEventCounterCollectionModule = builder.Configuration.GetValue<bool>("ApplicationInsights:EnableEventCounterCollectionModule", true);
            options.EnableHeartbeat = builder.Configuration.GetValue<bool>("ApplicationInsights:EnableHeartbeat", true);
            options.DeveloperMode = builder.Configuration.GetValue<bool>("ApplicationInsights:DeveloperMode", false);
        });

        Log.Information("Application Insights telemetry enabled with connection string");
    }
    else
    {
        Log.Warning("Application Insights connection string not configured. Telemetry will not be sent to Application Insights.");
    }

    // ===== Register Configuration Settings with Validation =====
    builder.Services.AddConfigurationSettings(builder.Configuration);

    // Add services to the container
    builder.Services.AddControllers()
        .AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
        });

    // Add API Explorer for Swagger
    builder.Services.AddEndpointsApiExplorer();

    // Add Swagger/OpenAPI
    builder.Services.AddSwaggerGen();
    SwaggerConfiguration.Configure(builder.Services);

    // Configure CORS with environment-specific policies
    builder.Services.ConfigureCorsPolicy(builder.Configuration, builder.Environment);

    // Configure JWT Authentication
    builder.Services.ConfigureJwtAuthentication(builder.Configuration);

    // Configure Authorization Policies
    builder.Services.ConfigureAuthorizationPolicies();

    // Configure Rate Limiting
    builder.Services.ConfigureRateLimiting(builder.Configuration);

    // Configure Caching (Redis + Response + Output)
    builder.Services.ConfigureCaching(builder.Configuration);

    // Configure Health Checks
    builder.Services.ConfigureHealthChecks(builder.Configuration);

    // Configure API Versioning
    builder.Services.ConfigureApiVersioning(builder.Configuration);

    // Add Application and Infrastructure layers
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Add Web layer services
    builder.Services.AddWebServices();

    // ===== Configure Security Services =====

    // Add security services (JWT, API Key, Input Sanitization, Data Protection)
    builder.Services.AddSecurityServices();

    // Configure Data Protection with secure key storage
    builder.Services.ConfigureDataProtection(builder.Configuration, builder.Environment);

    // Configure ASP.NET Core Identity with strong password policies (if using Identity)
    // Uncomment when Identity is fully integrated:
    // builder.Services.ConfigureIdentity();
    // builder.Services.ConfigurePasswordHasher();

    // Add ProblemDetails support
    builder.Services.AddProblemDetails();

    // Add Razor Pages and MVC views support
    builder.Services.AddControllersWithViews();
    builder.Services.AddRazorPages();

    // Add WebOptimizer for bundling and minification
    builder.Services.AddWebOptimizer(pipeline =>
    {
        // Bundle and minify CSS files
        pipeline.AddCssBundle("/css/bundle.css", "css/site.css", "css/modern-styles.css")
            .MinifyCssFiles();

        // Bundle and minify JavaScript files
        pipeline.AddJavaScriptBundle("/js/bundle.js", "js/site.js", "js/home.js")
            .MinifyJavaScriptFiles();
    });

    var app = builder.Build();

    // ===== Validate Configuration Settings on Startup =====
    try
    {
        app.Services.ValidateConfigurationSettings();
        Log.Information("Configuration validation completed successfully");
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "Configuration validation failed");
        throw;
    }

    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();

        // Enable Swagger middleware
        app.UseSwagger(options =>
        {
            options.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        // Enable Swagger UI with custom configuration
        app.UseSwaggerUI(options =>
        {
            // Build a swagger endpoint for each API version
            var provider = app.Services.GetRequiredService<Asp.Versioning.ApiExplorer.IApiVersionDescriptionProvider>();
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    $"CycleStore API {description.GroupName.ToUpperInvariant()}");
            }

            // Customize Swagger UI
            options.RoutePrefix = "api-docs";
            options.DocumentTitle = "CycleStore API Documentation";
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            options.DefaultModelsExpandDepth(2);
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.ShowExtensions();
            options.EnableValidator();

            // Custom CSS for branding
            options.InjectStylesheet("/css/swagger-custom.css");
        });
    }
    else
    {
        // Enable Swagger in production for API consumers
        app.UseSwagger(options =>
        {
            options.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        // Optionally enable Swagger UI in production (consider security)
        // app.UseSwaggerUI(...);

        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // ===== Middleware Pipeline (Order Matters!) =====

    // 1. Security headers (first to apply to all responses)
    app.UseMiddleware<SecurityHeadersMiddleware>();

    // 2. Request logging with correlation IDs (early to capture all requests)
    app.UseMiddleware<RequestLoggingMiddleware>();

    // 3. Performance monitoring (early to measure total time)
    app.UseMiddleware<PerformanceMonitoringMiddleware>();

    // 4. Global exception handling (catch any unhandled exceptions)
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // 5. HTTPS redirection (enforce HTTPS for all requests)
    app.UseHttpsRedirection();

    // 5.5. HSTS (HTTP Strict Transport Security) - automatic with HTTPS in production
    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }

    // 5.6. Response compression (must be before UseStaticFiles and other middleware)
    app.UseResponseCompression();

    // 6. WebOptimizer (before UseStaticFiles)
    app.UseWebOptimizer();

    // 7. Static files with caching headers for performance
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            // Cache static files for 1 year in production
            if (!app.Environment.IsDevelopment())
            {
                const int durationInSeconds = 60 * 60 * 24 * 365; // 1 year
                ctx.Context.Response.Headers.Append("Cache-Control", $"public,max-age={durationInSeconds}");
            }
            else
            {
                // In development, use shorter cache duration
                const int durationInSeconds = 60 * 5; // 5 minutes
                ctx.Context.Response.Headers.Append("Cache-Control", $"public,max-age={durationInSeconds}");
            }
        }
    });

    // 8. Routing
    app.UseRouting();

    // 9. CORS (must be after UseRouting and before UseAuthentication)
    var corsPolicy = app.Environment.IsDevelopment() ? "Development" : "Production";
    app.UseCors(corsPolicy);

    // 10. Rate limiting (before authentication to protect auth endpoints)
    app.UseRateLimiter();

    // 11. API Key Authentication (for external service integrations)
    app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

    // 12. Authentication (must be before authorization)
    app.UseAuthentication();

    // 13. Authorization
    app.UseAuthorization();

    // 14. Anti-forgery token validation (for state-changing operations)
    // Note: This is optional - can be disabled if using only API with JWT
    // app.UseMiddleware<AntiForgeryMiddleware>();

    // 15. Audit logging for sensitive operations
    app.UseMiddleware<AuditLoggingMiddleware>();

    // 16. Response caching
    app.UseResponseCaching();

    // 17. Output caching
    app.UseOutputCache();

    // ===== Endpoints =====

    // Health checks endpoint
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
        Predicate = _ => true
    });

    // Health checks for liveness probe (basic check)
    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live"),
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    // Health checks for readiness probe (includes database)
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    // Health checks UI (optional, for monitoring dashboard)
    app.MapHealthChecksUI(options =>
    {
        options.UIPath = "/health-ui";
        options.ApiPath = "/health-ui-api";
    });

    // Map controllers
    app.MapControllers();

    // Map default MVC route for views
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    // Map Razor Pages
    app.MapRazorPages();

    Log.Information("CycleStore Web Application started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program class accessible for integration tests
public partial class Program { }
