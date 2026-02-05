using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

public record GetMainCategoriesQuery : IRequest<List<ProductCategoryDto>>;
