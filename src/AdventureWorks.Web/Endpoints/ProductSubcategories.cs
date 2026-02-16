using AdventureWorks.Application.Features.ProductSubcategories.Queries.GetProductSubcategoryByName;
using MediatR;

namespace AdventureWorks.Web.Endpoints;

public class ProductSubcategories : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/product-subcategories")
            .WithTags("ProductSubcategories");

        group.MapGet("/by-name/{name}", async (string name, ISender sender) =>
        {
            var result = await sender.Send(new GetProductSubcategoryByNameQuery(name));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductSubcategoryByName")
        .WithOpenApi();
    }
}
