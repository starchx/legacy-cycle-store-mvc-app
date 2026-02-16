using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Application.Features.Products.Queries.GetProductByName;
using AdventureWorks.Application.Features.Products.Queries.GetProductColors;
using AdventureWorks.Application.Features.Products.Queries.GetProductSizes;
using AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;
using AdventureWorks.Application.Features.Products.Queries.GetProductWeights;
using MediatR;

namespace AdventureWorks.Web.Endpoints;

public class Products : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/{id:int}", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductById")
        .WithOpenApi();

        group.MapGet("/by-name/{name}", async (string name, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByNameQuery(name));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductByName")
        .WithOpenApi();

        group.MapGet("/by-category/{subcategoryId:int}", async (int subcategoryId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductsByCategoryQuery(subcategoryId));
            return Results.Ok(result);
        })
        .WithName("GetProductsByCategory")
        .WithOpenApi();

        group.MapGet("/{subcategoryId:int}/colors", async (int subcategoryId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductColorsQuery(subcategoryId));
            return Results.Ok(result);
        })
        .WithName("GetProductColors")
        .WithOpenApi();

        group.MapGet("/{subcategoryId:int}/weights", async (int subcategoryId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductWeightsQuery(subcategoryId));
            return Results.Ok(result);
        })
        .WithName("GetProductWeights")
        .WithOpenApi();

        group.MapGet("/{subcategoryId:int}/sizes", async (int subcategoryId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductSizesQuery(subcategoryId));
            return Results.Ok(result);
        })
        .WithName("GetProductSizes")
        .WithOpenApi();
    }
}
