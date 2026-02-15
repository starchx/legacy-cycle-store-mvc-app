using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Products.Queries.GetProductsList;

/// <summary>
/// Query to get a paginated list of products with optional filtering.
/// </summary>
public class GetProductsListQuery : IRequest<PaginatedList<ProductDto>>
{
    /// <summary>
    /// Gets or sets the page number (1-based).
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets the optional search term to filter by name or product number.
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Gets or sets whether to include only active products.
    /// </summary>
    public bool ActiveOnly { get; set; } = true;

    /// <summary>
    /// Gets or sets the optional subcategory ID to filter by.
    /// </summary>
    public int? SubcategoryId { get; set; }
}
