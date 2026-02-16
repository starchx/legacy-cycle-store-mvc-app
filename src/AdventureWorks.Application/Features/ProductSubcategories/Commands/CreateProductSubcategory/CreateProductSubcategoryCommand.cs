using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace AdventureWorks.Application.Features.ProductSubcategories.Commands.CreateProductSubcategory;

public record CreateProductSubcategoryCommand(int ProductCategoryID, string Name) : IRequest<ProductSubcategoryDto>;

public class CreateProductSubcategoryCommandValidator : AbstractValidator<CreateProductSubcategoryCommand>
{
    public CreateProductSubcategoryCommandValidator()
    {
        RuleFor(v => v.ProductCategoryID)
            .GreaterThan(0).WithMessage("ProductCategoryID must be greater than 0.");

        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
    }
}

public class CreateProductSubcategoryCommandHandler : IRequestHandler<CreateProductSubcategoryCommand, ProductSubcategoryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductSubcategoryCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductSubcategoryDto> Handle(CreateProductSubcategoryCommand request, CancellationToken cancellationToken)
    {
        var subcategory = new ProductSubcategory(request.ProductCategoryID, request.Name);

        _context.ProductSubcategories.Add(subcategory);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductSubcategoryDto>(subcategory);
    }
}
