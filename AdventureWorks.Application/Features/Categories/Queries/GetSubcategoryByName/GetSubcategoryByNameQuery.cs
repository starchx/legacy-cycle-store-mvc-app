using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Categories.Queries.GetSubcategoryByName;

public record GetSubcategoryByNameQuery(string Name) : IRequest<ProductSubcategoryDto>;
