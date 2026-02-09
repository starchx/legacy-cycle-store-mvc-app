using AdventureWorks.Application.Common.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Application.Common.Behaviours;

public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<AuthorizationBehaviour<TRequest, TResponse>> _logger;

    public AuthorizationBehaviour(ILogger<AuthorizationBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Authorization check for {RequestName}", requestName);

        // TODO: Implement authorization logic based on user context and permissions
        // This is a placeholder implementation that allows all requests
        // In a real application, you would:
        // 1. Get the current user from ICurrentUserService or similar
        // 2. Check if the user has required permissions/roles for this request
        // 3. Throw ForbiddenAccessException if unauthorized
        
        // Example authorization logic (commented out as it requires ICurrentUserService):
        // var authorizeAttributes = request.GetType().GetCustomAttributes<AuthorizeAttribute>();
        // if (authorizeAttributes.Any())
        // {
        //     var currentUser = _currentUserService.UserId;
        //     if (currentUser == null)
        //     {
        //         throw new UnauthorizedAccessException();
        //     }
        //     
        //     var requiredRoles = authorizeAttributes.SelectMany(a => a.Roles.Split(','));
        //     if (requiredRoles.Any() && !requiredRoles.Any(role => _currentUserService.IsInRole(role)))
        //     {
        //         throw new ForbiddenAccessException();
        //     }
        // }

        return await next();
    }
}
