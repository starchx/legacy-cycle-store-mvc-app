using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Application.Features.Products.Queries.GetProductByName;
using AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;
using AdventureWorks.Application.Features.Products.Queries.GetProductColors;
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
            return result != null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductById")
        .Produces(200)
        .Produces(404);

        group.MapGet("/by-name/{name}", async (string name, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByNameQuery(name));
            return result != null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductByName")
        .Produces(200)
        .Produces(404);

        group.MapGet("/by-category/{categoryId:int}", async (int categoryId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductsByCategoryQuery(categoryId));
            return Results.Ok(result);
        })
        .WithName("GetProductsByCategory")
        .Produces(200);

        group.MapGet("/colors", async (ISender sender) =>
        {
            var result = await sender.Send(new GetProductColorsQuery());
            return Results.Ok(result);
        })
        .WithName("GetProductColors")
        .Produces(200);
    }
}
