using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Commands.CreateProductCategory;

public record CreateProductCategoryCommand(string Name) : IRequest<ProductCategoryDto>;

public class CreateProductCategoryCommandValidator : AbstractValidator<CreateProductCategoryCommand>
{
    public CreateProductCategoryCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
    }
}

public class CreateProductCategoryCommandHandler : IRequestHandler<CreateProductCategoryCommand, ProductCategoryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCategoryCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductCategoryDto> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new ProductCategory(request.Name);

        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductCategoryDto>(category);
    }
}
