using Microsoft.AspNetCore.Authorization;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for authorization policies
/// </summary>
public static class AuthorizationConfiguration
{
    /// <summary>
    /// Configures authorization policies for role-based and claims-based access control
    /// </summary>
    public static IServiceCollection ConfigureAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Role-based policies
            options.AddPolicy("RequireAdministratorRole", policy =>
                policy.RequireRole("Administrator", "Admin"));

            options.AddPolicy("RequireManagerRole", policy =>
                policy.RequireRole("Manager", "Administrator", "Admin"));

            options.AddPolicy("RequireEmployeeRole", policy =>
                policy.RequireRole("Employee", "Manager", "Administrator", "Admin"));

            options.AddPolicy("RequireCustomerRole", policy =>
                policy.RequireRole("Customer"));

            // Claims-based policies
            options.AddPolicy("CanManageProducts", policy =>
                policy.RequireClaim("Permission", "Products.Manage", "Products.Write"));

            options.AddPolicy("CanViewProducts", policy =>
                policy.RequireClaim("Permission", "Products.View", "Products.Read", "Products.Manage"));

            options.AddPolicy("CanManageCategories", policy =>
                policy.RequireClaim("Permission", "Categories.Manage", "Categories.Write"));

            options.AddPolicy("CanViewCategories", policy =>
                policy.RequireClaim("Permission", "Categories.View", "Categories.Read", "Categories.Manage"));

            options.AddPolicy("CanManageOrders", policy =>
                policy.RequireClaim("Permission", "Orders.Manage", "Orders.Write"));

            options.AddPolicy("CanViewOrders", policy =>
                policy.RequireClaim("Permission", "Orders.View", "Orders.Read", "Orders.Manage"));

            options.AddPolicy("CanManageCustomers", policy =>
                policy.RequireClaim("Permission", "Customers.Manage", "Customers.Write"));

            options.AddPolicy("CanViewCustomers", policy =>
                policy.RequireClaim("Permission", "Customers.View", "Customers.Read", "Customers.Manage"));

            // Combination policies (role + claim)
            options.AddPolicy("CanDeleteProducts", policy =>
                policy.RequireRole("Administrator", "Manager")
                      .RequireClaim("Permission", "Products.Delete", "Products.Manage"));

            options.AddPolicy("CanProcessRefunds", policy =>
                policy.RequireRole("Administrator", "Manager")
                      .RequireClaim("Permission", "Orders.Refund", "Orders.Manage"));

            // Custom requirement-based policies
            options.AddPolicy("MustBeVerifiedUser", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(c => c.Type == "EmailVerified" && c.Value == "true")));

            options.AddPolicy("MinimumAge18", policy =>
                policy.Requirements.Add(new MinimumAgeRequirement(18)));

            // API-specific policies
            options.AddPolicy("ApiAccess", policy =>
                policy.RequireAuthenticatedUser()
                      .RequireClaim("scope", "api.access"));

            // Default fallback policy - requires authentication
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        // Register authorization handlers
        services.AddScoped<IAuthorizationHandler, MinimumAgeAuthorizationHandler>();

        return services;
    }
}

/// <summary>
/// Custom requirement for minimum age verification
/// </summary>
public class MinimumAgeRequirement : IAuthorizationRequirement
{
    public int MinimumAge { get; }

    public MinimumAgeRequirement(int minimumAge)
    {
        MinimumAge = minimumAge;
    }
}

/// <summary>
/// Handler for minimum age requirement
/// </summary>
public class MinimumAgeAuthorizationHandler : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAgeRequirement requirement)
    {
        var dateOfBirthClaim = context.User.FindFirst(c => c.Type == "DateOfBirth");

        if (dateOfBirthClaim == null)
        {
            return Task.CompletedTask;
        }

        if (DateTime.TryParse(dateOfBirthClaim.Value, out var dateOfBirth))
        {
            var age = DateTime.Today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
