using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Infrastructure.Data;
using AdventureWorks.Infrastructure.Data.Interceptors;
using AdventureWorks.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdventureWorks.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DateTime service
        services.AddSingleton<IDateTime, DateTimeService>();

        // Register interceptors
        services.AddScoped<AuditableEntityInterceptor>();
        services.AddScoped<DispatchDomainEventsInterceptor>();

        // Register DbContext
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var auditableInterceptor = serviceProvider.GetRequiredService<AuditableEntityInterceptor>();
            var domainEventsInterceptor = serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>();

            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));

            options.AddInterceptors(auditableInterceptor, domainEventsInterceptor);
        });

        // Register IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // Register database initialiser
        services.AddScoped<ApplicationDbContextInitialiser>();

        return services;
    }
}
