using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Application.Features.Products.Commands.DeleteProduct;
using AdventureWorks.Application.Features.Products.Commands.UpdateProduct;
using AdventureWorks.Application.Features.Products.Queries.GetProductByName;
using AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

namespace AdventureWorks.Web.Endpoints;

public class Products : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapGet("/", GetProductsByCategory)
            .WithName("GetProductsByCategory")
            .Produces<Application.Common.Models.PaginatedList<Application.Features.Products.Queries.Common.ProductDto>>(200);

        group.MapGet("/by-name/{name}", GetProductByName)
            .WithName("GetProductByName")
            .Produces<Application.Features.Products.Queries.Common.ProductDto>(200)
            .Produces(404);

        group.MapPost("/", CreateProduct)
            .WithName("CreateProduct")
            .Produces<int>(201)
            .ProducesValidationProblem();

        group.MapPut("/{id}", UpdateProduct)
            .WithName("UpdateProduct")
            .Produces(204)
            .Produces(404)
            .ProducesValidationProblem();

        group.MapDelete("/{id}", DeleteProduct)
            .WithName("DeleteProduct")
            .Produces(204)
            .Produces(404);
    }

    private static async Task<Ok<Application.Common.Models.PaginatedList<Application.Features.Products.Queries.Common.ProductDto>>> GetProductsByCategory(
        ISender sender,
        [FromQuery] int subcategoryId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetProductsByCategoryQuery(subcategoryId, pageNumber, pageSize);
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<Application.Features.Products.Queries.Common.ProductDto>, NotFound>> GetProductByName(
        ISender sender,
        string name)
    {
        var query = new GetProductByNameQuery(name);
        var result = await sender.Send(query);
        
        return result != null ? TypedResults.Ok(result) : TypedResults.NotFound();
    }

    private static async Task<Created<int>> CreateProduct(
        ISender sender,
        CreateProductCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/products/{id}", id);
    }

    private static async Task<Results<NoContent, NotFound, BadRequest>> UpdateProduct(
        ISender sender,
        int id,
        UpdateProductCommand command)
    {
        if (id != command.Id)
        {
            return TypedResults.BadRequest();
        }

        await sender.Send(command);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProduct(
        ISender sender,
        int id)
    {
        var command = new DeleteProductCommand(id);
        await sender.Send(command);
        return TypedResults.NoContent();
    }
}
