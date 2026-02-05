using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Application.Features.Products.Commands.DeleteProduct;
using AdventureWorks.Application.Features.Products.Commands.UpdateProduct;
using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Application.Features.Products.Queries.GetProductByName;
using AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;
using AdventureWorks.Application.Features.Products.Queries.GetProductColors;
using AdventureWorks.Application.Features.Products.Queries.GetProductSizes;
using AdventureWorks.Application.Features.Products.Queries.GetProductWeights;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdventureWorks.Web.Endpoints;

public class ProductsEndpoints : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/{id}", GetProductById);
        group.MapGet("/name/{name}", GetProductByName);
        group.MapGet("/category/{categoryId}", GetProductsByCategory);
        group.MapGet("/colors/{categoryId}", GetProductColors);
        group.MapGet("/sizes/{categoryId}", GetProductSizes);
        group.MapGet("/weights/{categoryId}", GetProductWeights);
        group.MapPost("/", CreateProduct);
        group.MapPut("/{id}", UpdateProduct);
        group.MapDelete("/{id}", DeleteProduct);
    }

    private async Task<Results<Ok<Application.Common.Models.ProductDto>, NotFound>> GetProductById(int id, ISender sender)
    {
        try
        {
            var result = await sender.Send(new GetProductByIdQuery(id));
            return TypedResults.Ok(result);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    private async Task<Results<Ok<Application.Common.Models.ProductDto>, NotFound>> GetProductByName(string name, ISender sender)
    {
        try
        {
            var result = await sender.Send(new GetProductByNameQuery(name));
            return TypedResults.Ok(result);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    private async Task<Ok<List<Application.Common.Models.ProductDto>>> GetProductsByCategory(int categoryId, ISender sender)
    {
        var result = await sender.Send(new GetProductsByCategoryQuery(categoryId));
        return TypedResults.Ok(result);
    }

    private async Task<Ok<List<string>>> GetProductColors(int categoryId, ISender sender)
    {
        var result = await sender.Send(new GetProductColorsQuery(categoryId));
        return TypedResults.Ok(result);
    }

    private async Task<Ok<List<string>>> GetProductSizes(int categoryId, ISender sender)
    {
        var result = await sender.Send(new GetProductSizesQuery(categoryId));
        return TypedResults.Ok(result);
    }

    private async Task<Ok<List<decimal>>> GetProductWeights(int categoryId, ISender sender)
    {
        var result = await sender.Send(new GetProductWeightsQuery(categoryId));
        return TypedResults.Ok(result);
    }

    private async Task<Results<Created<int>, BadRequest>> CreateProduct(CreateProductCommand command, ISender sender)
    {
        try
        {
            var id = await sender.Send(command);
            return TypedResults.Created($"/api/products/{id}", id);
        }
        catch (Application.Common.Exceptions.ValidationException)
        {
            return TypedResults.BadRequest();
        }
    }

    private async Task<Results<NoContent, NotFound, BadRequest>> UpdateProduct(int id, UpdateProductCommand command, ISender sender)
    {
        if (id != command.Id)
        {
            return TypedResults.BadRequest();
        }

        try
        {
            await sender.Send(command);
            return TypedResults.NoContent();
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }

    private async Task<Results<NoContent, NotFound>> DeleteProduct(int id, ISender sender)
    {
        try
        {
            await sender.Send(new DeleteProductCommand(id));
            return TypedResults.NoContent();
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return TypedResults.NotFound();
        }
    }
}
