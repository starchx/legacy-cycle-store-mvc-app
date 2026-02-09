using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Commands.CreateProductCategory;

public class CreateProductCategoryCommandHandler : IRequestHandler<CreateProductCategoryCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = ProductCategory.Create(request.Name);

        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}
