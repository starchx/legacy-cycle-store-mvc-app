using Asp.Versioning;
using CycleStore.Application.Features.Categories.Queries.GetCategoryByName;
using CycleStore.Application.Features.Categories.Queries.GetMainCategories;
using CycleStore.Application.Features.Categories.Queries.GetSubcategoryByName;
using CycleStore.Web.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CycleStore.Web.Controllers;

/// <summary>
/// Categories API - Manages product categories and subcategories
/// </summary>
/// <remarks>
/// This controller provides read-only operations for browsing the product category hierarchy.
/// Categories organize products into logical groups (e.g., Bikes, Accessories, Clothing).
/// Each category can contain multiple subcategories for more granular organization.
///
/// **Category Hierarchy:**
/// - **Category**: Top-level grouping (e.g., "Bikes")
/// - **Subcategory**: Second-level grouping (e.g., "Mountain Bikes", "Road Bikes")
/// - **Products**: Individual items within subcategories
///
/// **Rate Limits:**
/// - 100 requests per minute per IP address
/// - 1000 requests per hour per authenticated user
///
/// **Authentication:**
/// - All read operations (GET) are public and do not require authentication
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
[SwaggerTag("Browse and explore product categories and subcategories")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(IMediator mediator, ILogger<CategoriesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all main product categories
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/categories
    ///
    /// **Response:**
    /// Returns a list of all top-level product categories including:
    /// - Category ID and name
    /// - List of subcategories within each category
    /// - Product count per category and subcategory
    ///
    /// **Use Cases:**
    /// - Display main navigation menu
    /// - Show category browsing interface
    /// - Build product filtering dropdown
    ///
    /// **Example Categories:**
    /// - Bikes (Mountain Bikes, Road Bikes, Touring Bikes)
    /// - Components (Handlebars, Bottom Brackets, Brakes)
    /// - Clothing (Jerseys, Shorts, Socks)
    /// - Accessories (Helmets, Bottles, Pumps)
    /// </remarks>
    /// <returns>List of all main product categories with subcategories</returns>
    /// <response code="200">Returns the list of main categories</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet(Name = "GetAllCategories")]
    [ResponseCache(Duration = 1800, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept")]
    [SwaggerOperation(
        Summary = "Get all main categories",
        Description = "Retrieves all top-level product categories with their subcategories for navigation and filtering",
        OperationId = "GetAllCategories",
        Tags = new[] { "Categories" }
    )]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all main categories");

        var query = new GetMainCategoriesQuery();
        var result = await _mediator.Send(query);

        return Ok(ApiResponse<IEnumerable<object>>.SuccessResponse(
            result,
            "Categories retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }

    /// <summary>
    /// Retrieves a specific category by its name
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/categories/Bikes
    ///     GET /api/v1/categories/Components
    ///
    /// **Path Parameters:**
    /// - `name`: The category name (case-insensitive, URL-encoded if contains spaces)
    ///
    /// **Response:**
    /// Returns detailed category information including:
    /// - Category ID, name, and description
    /// - Complete list of subcategories
    /// - Links to related resources (HATEOAS)
    ///
    /// **Common Category Names:**
    /// - "Bikes"
    /// - "Components"
    /// - "Clothing"
    /// - "Accessories"
    ///
    /// **HATEOAS Links:**
    /// - Self link to this category
    /// - Links to each subcategory
    /// - Link to all products in this category
    /// </remarks>
    /// <param name="name">The category name (case-insensitive)</param>
    /// <returns>Category details with subcategories and HATEOAS links</returns>
    /// <response code="200">Returns the category details</response>
    /// <response code="400">Invalid category name format</response>
    /// <response code="404">Category not found</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("{name}", Name = "GetCategoryByName")]
    [ResponseCache(Duration = 1800, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept")]
    [SwaggerOperation(
        Summary = "Get category by name",
        Description = "Retrieves detailed information about a specific category including all its subcategories",
        OperationId = "GetCategoryByName",
        Tags = new[] { "Categories" }
    )]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByName(
        [FromRoute]
        [SwaggerParameter("The category name (case-insensitive)", Required = true)]
        string name)
    {
        _logger.LogInformation("Getting category by name: {CategoryName}", name);

        var query = new GetCategoryByNameQuery(name);
        var result = await _mediator.Send(query);

        // Add HATEOAS links
        var links = new Dictionary<string, string>
        {
            { "self", Url.Link("GetCategoryByName", new { name })! },
            { "all-categories", Url.Link("GetAllCategories", null)! }
        };

        return Ok(ApiResponse<object>.SuccessResponseWithLinks(
            result,
            links,
            $"Category '{name}' retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }

    /// <summary>
    /// Retrieves a specific subcategory by its name
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/v1/categories/subcategories/Mountain%20Bikes
    ///     GET /api/v1/categories/subcategories/Road%20Bikes
    ///
    /// **Path Parameters:**
    /// - `subcategoryName`: The subcategory name (case-insensitive, URL-encoded if contains spaces)
    ///
    /// **Response:**
    /// Returns detailed subcategory information including:
    /// - Subcategory ID, name, and description
    /// - Parent category information
    /// - Product count in this subcategory
    /// - Links to related resources (HATEOAS)
    ///
    /// **Common Subcategory Names:**
    /// - Under Bikes: "Mountain Bikes", "Road Bikes", "Touring Bikes"
    /// - Under Components: "Handlebars", "Bottom Brackets", "Brakes", "Chains"
    /// - Under Clothing: "Jerseys", "Shorts", "Socks", "Gloves"
    /// - Under Accessories: "Helmets", "Bottles and Cages", "Pumps", "Lights"
    ///
    /// **HATEOAS Links:**
    /// - Self link to this subcategory
    /// - Link to parent category
    /// - Link to all products in this subcategory
    /// </remarks>
    /// <param name="subcategoryName">The subcategory name (case-insensitive)</param>
    /// <returns>Subcategory details with HATEOAS links</returns>
    /// <response code="200">Returns the subcategory details</response>
    /// <response code="400">Invalid subcategory name format</response>
    /// <response code="404">Subcategory not found</response>
    /// <response code="429">Too many requests - rate limit exceeded</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("subcategories/{subcategoryName}", Name = "GetSubcategoryByName")]
    [ResponseCache(Duration = 1800, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept")]
    [SwaggerOperation(
        Summary = "Get subcategory by name",
        Description = "Retrieves detailed information about a specific subcategory including its parent category",
        OperationId = "GetSubcategoryByName",
        Tags = new[] { "Categories" }
    )]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSubcategoryByName(
        [FromRoute]
        [SwaggerParameter("The subcategory name (case-insensitive)", Required = true)]
        string subcategoryName)
    {
        _logger.LogInformation("Getting subcategory: {SubcategoryName}", subcategoryName);

        var query = new GetSubcategoryByNameQuery(subcategoryName);
        var result = await _mediator.Send(query);

        // Add HATEOAS links
        var links = new Dictionary<string, string>
        {
            { "self", Url.Link("GetSubcategoryByName", new { subcategoryName })! },
            { "all-categories", Url.Link("GetAllCategories", null)! }
        };

        return Ok(ApiResponse<object>.SuccessResponseWithLinks(
            result,
            links,
            $"Subcategory '{subcategoryName}' retrieved successfully",
            HttpContext.Items["CorrelationId"]?.ToString(),
            "1.0"
        ));
    }
}
