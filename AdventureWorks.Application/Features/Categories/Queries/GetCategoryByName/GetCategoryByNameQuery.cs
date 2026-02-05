using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Categories.Queries.GetCategoryByName;

public record GetCategoryByNameQuery(string Name) : IRequest<ProductCategoryDto>;
