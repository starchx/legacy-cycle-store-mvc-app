using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AdventureWorks.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register MediatR with pipeline behaviors
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            
            // Register pipeline behaviors in order
            cfg.AddOpenBehavior(typeof(Common.Behaviours.UnhandledExceptionBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.AuthorizationBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.ValidationBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.LoggingBehaviour<,>));
            cfg.AddOpenBehavior(typeof(Common.Behaviours.PerformanceBehaviour<,>));
        });

        return services;
    }
}
