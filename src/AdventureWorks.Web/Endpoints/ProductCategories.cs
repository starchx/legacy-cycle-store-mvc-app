using AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategories;
using AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategoryByName;
using MediatR;

namespace AdventureWorks.Web.Endpoints;

public class ProductCategories : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/product-categories")
            .WithTags("ProductCategories");

        group.MapGet("/", async (ISender sender) =>
        {
            var result = await sender.Send(new GetProductCategoriesQuery());
            return Results.Ok(result);
        })
        .WithName("GetProductCategories")
        .WithOpenApi();

        group.MapGet("/by-name/{name}", async (string name, ISender sender) =>
        {
            var result = await sender.Send(new GetProductCategoryByNameQuery(name));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductCategoryByName")
        .WithOpenApi();
    }
}
