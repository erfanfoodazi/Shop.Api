using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Carts.Commands.UpdateCart
{
    public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
    {
        public UpdateCartCommandValidator()
        {
                        RuleFor(x => x.Cart)
                .NotNull().WithMessage("Cart cannot be null.");

            RuleFor(x => x.Cart.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.")
                .When(x => x.Cart is not null);

            RuleFor(x => x.Items)
                .NotNull().WithMessage("Cart items cannot be null.");

            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(i => i.ProductId)
                        .GreaterThan(0).WithMessage("Product Id must be greater than zero.");

                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
                })
                .When(x => x.Items is not null);
        }
    }
}