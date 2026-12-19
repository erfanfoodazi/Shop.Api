using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Products.Commands.DeactivateProduct
{
    public class DeactivateProductValidator : AbstractValidator<DeactivateProductCommand>
    {
        public DeactivateProductValidator()
        {
            RuleFor(x => x.productId)
                .GreaterThan(0).WithMessage("Product Id must be greater than zero.");

            RuleFor(x => x.sellerId)
                .GreaterThan(0).WithMessage("Seller Id must be greater than zero.");
        }
    }
}
