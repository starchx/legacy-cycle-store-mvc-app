using CycleStore.Application.Features.Categories.Queries.GetCategoryByName;
using CycleStore.Application.Features.Categories.Queries.GetMainCategories;
using CycleStore.Application.Features.Categories.Queries.GetSubcategoryByName;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CycleStore.Web.Controllers;

/// <summary>
/// Categories controller for managing product categories
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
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
    /// Get all main categories
    /// </summary>
    /// <returns>List of main product categories</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all main categories");

        var query = new GetMainCategoriesQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Get category by name
    /// </summary>
    /// <param name="name">Category name</param>
    /// <returns>Category details with subcategories</returns>
    [HttpGet("{name}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByName(string name)
    {
        _logger.LogInformation("Getting category by name: {CategoryName}", name);

        var query = new GetCategoryByNameQuery(name);
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Get subcategory by name
    /// </summary>
    /// <param name="subcategoryName">Subcategory name</param>
    /// <returns>Subcategory details</returns>
    [HttpGet("subcategories/{subcategoryName}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSubcategoryByName(string subcategoryName)
    {
        _logger.LogInformation("Getting subcategory: {SubcategoryName}", subcategoryName);

        var query = new GetSubcategoryByNameQuery(subcategoryName);
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
