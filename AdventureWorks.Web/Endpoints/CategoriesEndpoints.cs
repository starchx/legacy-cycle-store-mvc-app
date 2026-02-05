using AdventureWorks.Application.Features.Categories.Queries.GetCategories;
using AdventureWorks.Application.Features.Categories.Queries.GetCategoryByName;
using AdventureWorks.Application.Features.Categories.Queries.GetSubcategoryByName;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdventureWorks.Web.Endpoints;

public class CategoriesEndpoints : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/categories");

        group.MapGet("/", GetCategories);
        group.MapGet("/name/{name}", GetCategoryByName);
        group.MapGet("/subcategories/name/{name}", GetSubcategoryByName);
    }

    private async Task<Ok<List<Application.Common.Models.ProductCategoryDto>>> GetCategories(ISender sender)
    {
        var result = await sender.Send(new GetCategoriesQuery());
        return TypedResults.Ok(result);
    }

    private async Task<Results<Ok<Application.Common.Models.ProductCategoryDto>, NotFound>> GetCategoryByName(string name, ISender sender)
    {
        try
        {
            var result = await sender.Send(new GetCategoryByNameQuery(name));
            return TypedResults.Ok(result);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    private async Task<Results<Ok<Application.Common.Models.ProductSubcategoryDto>, NotFound>> GetSubcategoryByName(string name, ISender sender)
    {
        try
        {
            var result = await sender.Send(new GetSubcategoryByNameQuery(name));
            return TypedResults.Ok(result);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
}
