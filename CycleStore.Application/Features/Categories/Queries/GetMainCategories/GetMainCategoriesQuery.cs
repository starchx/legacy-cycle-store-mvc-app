using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Categories.Queries.GetMainCategories;

/// <summary>
/// Query to get all main product categories.
/// </summary>
public class GetMainCategoriesQuery : IRequest<List<CategoryDto>>
{
}
