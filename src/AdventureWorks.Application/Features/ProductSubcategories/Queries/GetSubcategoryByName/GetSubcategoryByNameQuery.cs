using AdventureWorks.Application.Features.ProductSubcategories.Queries.Common;

namespace AdventureWorks.Application.Features.ProductSubcategories.Queries.GetSubcategoryByName;

public record GetSubcategoryByNameQuery(string Name) : IRequest<ProductSubcategoryDetailDto?>;
