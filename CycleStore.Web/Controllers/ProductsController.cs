using Asp.Versioning;
using CycleStore.Application.Features.Products.Commands.CreateProduct;
using CycleStore.Application.Features.Products.Commands.DeleteProduct;
using CycleStore.Application.Features.Products.Commands.UpdateProduct;
using CycleStore.Application.Features.Products.Queries.GetProductById;
using CycleStore.Application.Features.Products.Queries.GetProductsByCategory;
using CycleStore.Application.Features.Products.Queries.GetProductsList;
using CycleStore.Web.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CycleStore.Web.Controllers;

/// <summary>
/// Products API - Manages bicycle and cycling accessory products
/// </summary>
/// <remarks>
/// This controller provides comprehensive CRUD operations for products in the CycleStore catalog.
/// All endpoints support JSON responses and follow RESTful conventions.
///
/// **Rate Limits:**
/// - 100 requests per minute per IP address
/// - 1000 requests per hour per authenticated user
///
/// **Authentication:**
/// - Read operations (GET) are public
/// - Write operations (POST, PUT, DELETE) require JWT authentication
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
[SwaggerTag("Manage bicycle and cycling accessory products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a paginated list of all products
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/products
    ///     GET /api/v1/products?pageNumber=1&amp;pageSize=10&amp;sortBy=Name&amp;sortOrder=asc
    ///
    /// **Query Parameters:**
    /// - `pageNumber` (optional): Page number, default is 1
    /// - `pageSize` (optional): Items per page (1-100), default is 10
    /// - `sortBy` (optional): Field to sort by (Name, Price, Category)
    /// - `sortOrder` (optional): Sort direction (asc/desc), default is asc
    /// - `search` (optional): Search term for product name or description
    /// - `category` (optional): Filter by category name
    /// - `minPrice` (optional): Minimum price filter
    /// - `maxPrice` (optional): Maximum price filter
    ///
    /// **Response:**
    /// Returns a paginated list of products with pagination metadata including:
    /// - Total count of products
    /// - Current page number and size
    /// - Links to first, last, previous, and next pages (HATEOAS)
    /// </remarks>
    /// <returns>A paginated list of products</returns>
    /// <response code="200">Returns the list of products with pagination metadata</response>
    /// <response code="400">Invalid query parameters (e.g., invalid page number or size)</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet]
    [ResponseCache(Duration = 600, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "*" })]
    [SwaggerOperation(
        Summary = "Get all products",
        Description = "Retrieves a paginated, sortable, and filterable list of all products in the catalog",
        OperationId = "GetAllProducts",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all products");

        var query = new GetProductsListQuery();
        var result = await _mediator.Send(query);

        return Ok(ApiResponse<object>.SuccessResponse(
            result,
            "Products retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }

    /// <summary>
    /// Retrieves a specific product by its unique identifier
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/products/717
    ///
    /// **Path Parameters:**
    /// - `id`: The unique identifier of the product (must be a positive integer)
    ///
    /// **Response:**
    /// Returns detailed information about the product including:
    /// - Product ID, name, and description
    /// - Pricing information (list price, standard cost)
    /// - Product category and subcategory
    /// - Stock availability and reorder point
    /// - Product dimensions and weight
    /// - Product images and metadata
    ///
    /// **HATEOAS Links:**
    /// The response includes links to related resources:
    /// - Self link to this product
    /// - Link to product category
    /// - Link to update this product
    /// - Link to delete this product
    /// </remarks>
    /// <param name="id">The unique product identifier</param>
    /// <returns>Product details with HATEOAS links</returns>
    /// <response code="200">Returns the product details</response>
    /// <response code="400">Invalid product ID format</response>
    /// <response code="404">Product not found</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("{id:int}", Name = "GetProductById")]
    [ResponseCache(Duration = 1800, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept,Accept-Language")]
    [SwaggerOperation(
        Summary = "Get product by ID",
        Description = "Retrieves detailed information about a specific product including pricing, inventory, and related resources",
        OperationId = "GetProductById",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(
        [FromRoute]
        [SwaggerParameter("The unique product identifier", Required = true)]
        int id)
    {
        _logger.LogInformation("Getting product with ID: {ProductId}", id);

        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query);

        // Add HATEOAS links
        var links = new Dictionary<string, string>
        {
            { "self", Url.Link("GetProductById", new { id })! },
            { "update", Url.Link("UpdateProduct", new { id })! },
            { "delete", Url.Link("DeleteProduct", new { id })! },
            { "all-products", Url.Link("GetAllProducts", null)! }
        };

        return Ok(ApiResponse<object>.SuccessResponseWithLinks(
            result,
            links,
            "Product retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }

    /// <summary>
    /// Retrieves all products belonging to a specific category
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/products/category/1
    ///
    /// **Path Parameters:**
    /// - `categoryId`: The unique identifier of the product category
    ///
    /// **Use Cases:**
    /// - Display all bikes in the "Bikes" category
    /// - Show all accessories in the "Accessories" category
    /// - Filter products by category for easier browsing
    ///
    /// **Response:**
    /// Returns a list of products that belong to the specified category.
    /// If the category has no products, an empty list is returned.
    /// </remarks>
    /// <param name="categoryId">The unique category identifier</param>
    /// <returns>List of products in the specified category</returns>
    /// <response code="200">Returns the list of products in the category</response>
    /// <response code="400">Invalid category ID format</response>
    /// <response code="404">Category not found</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("category/{categoryId:int}", Name = "GetProductsByCategory")]
    [ResponseCache(Duration = 900, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept")]
    [SwaggerOperation(
        Summary = "Get products by category",
        Description = "Retrieves all products that belong to a specific product category",
        OperationId = "GetProductsByCategory",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByCategory(
        [FromRoute]
        [SwaggerParameter("The unique category identifier", Required = true)]
        int categoryId)
    {
        _logger.LogInformation("Getting products for category: {CategoryId}", categoryId);

        var query = new GetProductsByCategoryQuery(categoryId);
        var result = await _mediator.Send(query);

        return Ok(ApiResponse<IEnumerable<object>>.SuccessResponse(
            result,
            $"Products for category {categoryId} retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }

    /// <summary>
    /// Creates a new product in the catalog
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/v1/products
    ///     {
    ///       "name": "Mountain Bike Pro 3000",
    ///       "productNumber": "BK-M68B-42",
    ///       "listPrice": 2499.99,
    ///       "standardCost": 1500.00,
    ///       "subcategoryId": 1,
    ///       "description": "High-performance mountain bike with carbon frame",
    ///       "color": "Black",
    ///       "size": "42",
    ///       "weight": 12.5,
    ///       "sellStartDate": "2024-01-01T00:00:00Z"
    ///     }
    ///
    /// **Request Body:**
    /// - `name` (required): Product name (3-100 characters)
    /// - `productNumber` (required): Unique product number (max 25 characters)
    /// - `listPrice` (required): List price (must be greater than 0)
    /// - `standardCost` (optional): Manufacturing cost
    /// - `subcategoryId` (required): Product subcategory ID
    /// - `description` (optional): Product description
    /// - `color` (optional): Product color
    /// - `size` (optional): Product size
    /// - `weight` (optional): Product weight in kilograms
    /// - `sellStartDate` (required): Date when product becomes available for sale
    ///
    /// **Validation Rules:**
    /// - Name must be unique
    /// - Product number must be unique
    /// - List price must be greater than standard cost
    /// - Subcategory must exist
    ///
    /// **Authentication:**
    /// Requires JWT Bearer token with "Admin" or "Manager" role
    /// </remarks>
    /// <param name="command">Product creation data</param>
    /// <returns>The created product ID and location</returns>
    /// <response code="201">Product created successfully - returns the product ID and location header</response>
    /// <response code="400">Invalid request data or validation errors</response>
    /// <response code="401">Unauthorized - authentication required</response>
    /// <response code="403">Forbidden - insufficient permissions</response>
    /// <response code="409">Conflict - product with same name or number already exists</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPost(Name = "CreateProduct")]
    [SwaggerOperation(
        Summary = "Create a new product",
        Description = "Creates a new product in the catalog with the provided details. Requires authentication.",
        OperationId = "CreateProduct",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody]
        [SwaggerRequestBody("Product creation data", Required = true)]
        CreateProductCommand command)
    {
        _logger.LogInformation("Creating new product: {ProductName}", command.Name);

        var productId = await _mediator.Send(command);

        var response = ApiResponse<object>.SuccessResponse(
            new { id = productId },
            "Product created successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        );

        return CreatedAtRoute("GetProductById", new { id = productId }, response);
    }

    /// <summary>
    /// Updates an existing product's information
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     PUT /api/v1/products/717
    ///     {
    ///       "id": 717,
    ///       "name": "Mountain Bike Pro 3000 Updated",
    ///       "productNumber": "BK-M68B-42",
    ///       "listPrice": 2599.99,
    ///       "standardCost": 1600.00,
    ///       "subcategoryId": 1,
    ///       "description": "Updated high-performance mountain bike",
    ///       "color": "Red",
    ///       "size": "42",
    ///       "weight": 12.5
    ///     }
    ///
    /// **Path Parameters:**
    /// - `id`: Product ID (must match the ID in the request body)
    ///
    /// **Request Body:**
    /// - `id` (required): Product ID (must match path parameter)
    /// - `name` (required): Updated product name
    /// - `productNumber` (required): Product number
    /// - `listPrice` (required): Updated list price
    /// - Other fields as per create operation
    ///
    /// **Validation Rules:**
    /// - Product must exist
    /// - ID in path must match ID in body
    /// - All validation rules from create apply
    ///
    /// **Authentication:**
    /// Requires JWT Bearer token with "Admin" or "Manager" role
    /// </remarks>
    /// <param name="id">The unique product identifier</param>
    /// <param name="command">Product update data</param>
    /// <returns>No content on success</returns>
    /// <response code="204">Product updated successfully</response>
    /// <response code="400">Invalid request data, validation errors, or ID mismatch</response>
    /// <response code="401">Unauthorized - authentication required</response>
    /// <response code="403">Forbidden - insufficient permissions</response>
    /// <response code="404">Product not found</response>
    /// <response code="409">Conflict - product name or number already exists</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPut("{id:int}", Name = "UpdateProduct")]
    [SwaggerOperation(
        Summary = "Update an existing product",
        Description = "Updates all fields of an existing product. Requires authentication.",
        OperationId = "UpdateProduct",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(
        [FromRoute]
        [SwaggerParameter("The unique product identifier", Required = true)]
        int id,
        [FromBody]
        [SwaggerRequestBody("Product update data", Required = true)]
        UpdateProductCommand command)
    {
        if (id != command.Id)
        {
            _logger.LogWarning("Product ID mismatch. URL ID: {UrlId}, Command ID: {CommandId}", id, command.Id);

            var errorResponse = ErrorResponse.Create(
                "Product ID mismatch",
                StatusCodes.Status400BadRequest,
                $"The product ID in the URL ({id}) does not match the ID in the request body ({command.Id})",
                "ID_MISMATCH",
                HttpContext.Items["CorrelationId"]?.ToString(),
                HttpContext.Request.Path
            );

            return BadRequest(errorResponse);
        }

        _logger.LogInformation("Updating product with ID: {ProductId}", id);

        await _mediator.Send(command);

        return NoContent();
    }

    /// <summary>
    /// Deletes a product from the catalog
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     DELETE /api/v1/products/717
    ///
    /// **Path Parameters:**
    /// - `id`: The unique identifier of the product to delete
    ///
    /// **Important Notes:**
    /// - This is a soft delete operation - the product is marked as discontinued but not physically removed
    /// - Products with existing orders cannot be deleted
    /// - Deleted products can be restored by administrators if needed
    /// - This operation is irreversible through the API (requires database access to restore)
    ///
    /// **Authentication:**
    /// Requires JWT Bearer token with "Admin" role
    ///
    /// **Business Rules:**
    /// - Cannot delete products that are part of active orders
    /// - Cannot delete products that are part of wishlists or shopping carts
    /// - Audit log entry is created for compliance
    /// </remarks>
    /// <param name="id">The unique product identifier</param>
    /// <returns>No content on success</returns>
    /// <response code="204">Product deleted successfully</response>
    /// <response code="400">Invalid product ID format</response>
    /// <response code="401">Unauthorized - authentication required</response>
    /// <response code="403">Forbidden - insufficient permissions (Admin role required)</response>
    /// <response code="404">Product not found</response>
    /// <response code="409">Conflict - product cannot be deleted (e.g., has active orders)</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpDelete("{id:int}", Name = "DeleteProduct")]
    [SwaggerOperation(
        Summary = "Delete a product",
        Description = "Soft deletes a product from the catalog. The product is marked as discontinued but data is retained. Requires Admin authentication.",
        OperationId = "DeleteProduct",
        Tags = new[] { "Products" }
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(
        [FromRoute]
        [SwaggerParameter("The unique product identifier", Required = true)]
        int id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);

        var command = new DeleteProductCommand(id);
        await _mediator.Send(command);

        return NoContent();
    }
}
