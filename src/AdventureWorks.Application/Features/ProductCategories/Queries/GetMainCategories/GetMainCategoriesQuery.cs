using AdventureWorks.Application.Features.ProductCategories.Queries.Common;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

public record GetMainCategoriesQuery : IRequest<List<ProductCategoryDto>>;
