using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Application.Features.Products.Queries.GetProductByName;
using AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdventureWorks.Web.Endpoints.Products;

public class ProductsEndpoints : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/{name}", GetProductByName)
            .WithName("GetProductByName")
            .WithOpenApi();

        group.MapGet("/category/{categoryName}", GetProductsByCategory)
            .WithName("GetProductsByCategory")
            .WithOpenApi();

        group.MapGet("/id/{id:int}", GetProductById)
            .WithName("GetProductById")
            .WithOpenApi();
    }

    private static async Task<Results<Ok<Application.Common.Models.ProductDto>, NotFound>> GetProductByName(
        string name,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByNameQuery(name);
        var result = await sender.Send(query, cancellationToken);

        return result != null
            ? TypedResults.Ok(result)
            : TypedResults.NotFound();
    }

    private static async Task<Ok<List<Application.Common.Models.ProductDto>>> GetProductsByCategory(
        string categoryName,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetProductsByCategoryQuery(categoryName);
        var result = await sender.Send(query, cancellationToken);

        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<Application.Common.Models.ProductDto>, NotFound>> GetProductById(
        int id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);
        var result = await sender.Send(query, cancellationToken);

        return result != null
            ? TypedResults.Ok(result)
            : TypedResults.NotFound();
    }
}
