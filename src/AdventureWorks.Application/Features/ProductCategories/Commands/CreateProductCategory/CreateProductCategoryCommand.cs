using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Commands.CreateProductCategory;

public record CreateProductCategoryCommand(string Name) : IRequest<int>;
