using AdventureWorks.Application.Features.ProductCategories.Queries.Common;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetCategoryByName;

public record GetCategoryByNameQuery(string Name) : IRequest<ProductCategoryDto?>;
