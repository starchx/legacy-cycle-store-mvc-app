using AdventureWorks.Application.Common.Exceptions;
using MediatR;
using System.Reflection;

namespace AdventureWorks.Application.Common.Behaviours;

public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public AuthorizationBehaviour()
    {
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var authorizeAttributes = request.GetType().GetCustomAttributes<AuthorizeAttribute>();

        if (authorizeAttributes.Any())
        {
            // For now, we implement a basic authorization check
            // In a real application, this would check user identity and claims
            // Since this is a demo application without authentication configured,
            // we'll allow all requests but maintain the structure for future implementation
            
            // Example implementation (commented out for demo):
            // var currentUser = _currentUserService.User;
            // if (currentUser == null)
            // {
            //     throw new UnauthorizedAccessException("User is not authenticated.");
            // }
            
            // Check for role requirements
            var roleAttributes = authorizeAttributes.Where(a => !string.IsNullOrWhiteSpace(a.Roles));
            if (roleAttributes.Any())
            {
                // Example: Check if user has required roles
                // var requiredRoles = roleAttributes.SelectMany(a => a.Roles.Split(',')).Distinct();
                // if (!requiredRoles.Any(role => currentUser.IsInRole(role)))
                // {
                //     throw new ForbiddenAccessException("User does not have required roles.");
                // }
            }

            // Check for policy requirements
            var policyAttributes = authorizeAttributes.Where(a => !string.IsNullOrWhiteSpace(a.Policy));
            if (policyAttributes.Any())
            {
                // Example: Check if user meets policy requirements
                // foreach (var policy in policyAttributes.Select(a => a.Policy))
                // {
                //     var authorized = await _authorizationService.AuthorizeAsync(currentUser, policy);
                //     if (!authorized)
                //     {
                //         throw new ForbiddenAccessException($"User does not meet policy requirements: {policy}");
                //     }
                // }
            }
        }

        // User is authorized / authorization not required
        return await next();
    }
}

/// <summary>
/// Specifies that the class or method requires authorization.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class AuthorizeAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the roles that are allowed to access the resource.
    /// </summary>
    public string Roles { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the policy name that determines access to the resource.
    /// </summary>
    public string Policy { get; set; } = string.Empty;

    public AuthorizeAttribute() { }

    public AuthorizeAttribute(string roles)
    {
        Roles = roles;
    }
}
