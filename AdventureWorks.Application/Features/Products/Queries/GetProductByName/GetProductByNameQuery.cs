using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductByName;

public record GetProductByNameQuery(string Name) : IRequest<ProductDto?>;
