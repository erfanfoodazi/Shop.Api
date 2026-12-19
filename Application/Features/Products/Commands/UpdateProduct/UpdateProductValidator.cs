using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductValidator
    : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.productId)
                .GreaterThan(0);

            RuleFor(x => x.Name)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Name cannot be empty.")
                .MaximumLength(150);

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .Must(BeMaxTwoDec)
                .WithMessage("Price must have at most two decimal places.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0);

            RuleFor(x => x.SellerId)
                .GreaterThan(0).WithMessage("Seller Id must be greater than zero.");
        }

        private bool BeMaxTwoDec(decimal value)
        {
            return value % 0.01m == 0;
        }
    }
}

