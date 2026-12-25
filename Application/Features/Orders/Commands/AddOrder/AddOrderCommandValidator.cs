using FluentValidation;

namespace Application.Features.Orders.Commands.AddOrder
{
    public class AddOrderCommandValidator : AbstractValidator<AddOrderCommand>
    {
        public AddOrderCommandValidator()
        {
            RuleFor(x => x.userId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");

            RuleFor(x => x.Items)
                .NotNull().WithMessage("Order items cannot be null.")
                .NotEmpty().WithMessage("Order must have at least one item.");

            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(i => i.ProductId)
                        .GreaterThan(0).WithMessage("Product Id must be greater than zero.");

                    item.RuleFor(i => i.ProductName)
                        .NotEmpty().WithMessage("Product name cannot be empty.")
                        .MaximumLength(200).WithMessage("Product name cannot exceed 200 characters.");

                    item.RuleFor(i => i.UnitPrice)
                        .GreaterThan(0).WithMessage("Unit price must be greater than zero.");

                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
                })
                .When(x => x.Items is not null);
        }
    }
}
