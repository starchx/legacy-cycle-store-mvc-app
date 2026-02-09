using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategories;

public record GetProductCategoriesQuery : IRequest<List<ProductCategoryDto>>;
