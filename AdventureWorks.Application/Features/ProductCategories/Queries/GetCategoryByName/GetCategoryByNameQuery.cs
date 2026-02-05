using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetCategoryByName;

public record GetCategoryByNameQuery(string Name) : IRequest<ProductCategoryDto?>;
