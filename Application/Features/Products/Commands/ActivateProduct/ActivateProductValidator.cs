using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Products.Commands.ActivateProduct
{
    public class ActivateProductValidator : AbstractValidator<ActivateProductCommand>
    {
        public ActivateProductValidator()
        {
            RuleFor(x => x.productId)
                .GreaterThan(0).WithMessage("Product Id must be greater than zero.");
        }
    }
}
