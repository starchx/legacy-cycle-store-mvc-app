using AdventureWorks.Application.Features.ProductCategories.Queries.GetCategoryByName;
using AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdventureWorks.Web.Endpoints.ProductCategories;

public class ProductCategoriesEndpoints : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/categories")
            .WithTags("Product Categories");

        group.MapGet("/", GetMainCategories)
            .WithName("GetMainCategories")
            .WithOpenApi();

        group.MapGet("/{name}", GetCategoryByName)
            .WithName("GetCategoryByName")
            .WithOpenApi();
    }

    private static async Task<Ok<List<Application.Common.Models.ProductCategoryDto>>> GetMainCategories(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetMainCategoriesQuery();
        var result = await sender.Send(query, cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<Application.Common.Models.ProductCategoryDto>, NotFound>> GetCategoryByName(
        string name,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryByNameQuery(name);
        var result = await sender.Send(query, cancellationToken);

        return result != null
            ? TypedResults.Ok(result)
            : TypedResults.NotFound();
    }
}
