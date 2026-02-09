using AdventureWorks.Application.Features.ProductCategories.Queries.GetCategoryByName;
using AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

namespace AdventureWorks.Web.Endpoints;

public class ProductCategories : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/categories")
            .WithTags("ProductCategories")
            .WithOpenApi();

        group.MapGet("/", GetMainCategories)
            .WithName("GetMainCategories")
            .Produces<List<Application.Features.ProductCategories.Queries.Common.ProductCategoryDto>>(200);

        group.MapGet("/by-name/{name}", GetCategoryByName)
            .WithName("GetCategoryByName")
            .Produces<Application.Features.ProductCategories.Queries.Common.ProductCategoryDto>(200)
            .Produces(404);
    }

    private static async Task<Ok<List<Application.Features.ProductCategories.Queries.Common.ProductCategoryDto>>> GetMainCategories(
        ISender sender)
    {
        var query = new GetMainCategoriesQuery();
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<Application.Features.ProductCategories.Queries.Common.ProductCategoryDto>, NotFound>> GetCategoryByName(
        ISender sender,
        string name)
    {
        var query = new GetCategoryByNameQuery(name);
        var result = await sender.Send(query);
        
        return result != null ? TypedResults.Ok(result) : TypedResults.NotFound();
    }
}
