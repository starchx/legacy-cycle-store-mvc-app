using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<List<ProductCategoryDto>>;
