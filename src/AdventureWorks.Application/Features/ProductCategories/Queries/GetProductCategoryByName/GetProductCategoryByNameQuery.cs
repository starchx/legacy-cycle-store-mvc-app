using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategoryByName;

public record GetProductCategoryByNameQuery(string Name) : IRequest<ProductCategoryDto?>;
