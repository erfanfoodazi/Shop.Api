using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Products.Commands.IncreaseStockProduct
{
    public class IncreaseStockProductValidator : AbstractValidator<IncreaseStockProductCommand>
    {
        public IncreaseStockProductValidator()
        {
            RuleFor(x => x.productId)
                .GreaterThan(0).WithMessage("Product Id must be greater than zero.");

            RuleFor(x => x.quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

            RuleFor(x => x.sellerId)
                .GreaterThan(0).WithMessage("Seller Id must be greater than zero.");
        }
    }
}
