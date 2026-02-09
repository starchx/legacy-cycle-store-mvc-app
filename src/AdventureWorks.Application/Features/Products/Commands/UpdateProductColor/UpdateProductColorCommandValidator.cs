using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductColor;

public class UpdateProductColorCommandValidator : AbstractValidator<UpdateProductColorCommand>
{
    public UpdateProductColorCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0");

        RuleFor(x => x.Color)
            .MaximumLength(15).WithMessage("Color must not exceed 15 characters")
            .When(x => !string.IsNullOrEmpty(x.Color));
    }
}
