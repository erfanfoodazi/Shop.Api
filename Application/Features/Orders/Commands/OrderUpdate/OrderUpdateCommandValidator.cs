using FluentValidation;

namespace Application.Features.Orders.Commands.OrderUpdate
{
    public class OrderUpdateCommandValidator : AbstractValidator<OrderUpdateCommand>
    {
        public OrderUpdateCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Order Id must be greater than zero.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");

            RuleFor(x => x.Items)
                .NotNull().WithMessage("Items cannot be null.")
                .NotEmpty().WithMessage("Items cannot be empty.");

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
