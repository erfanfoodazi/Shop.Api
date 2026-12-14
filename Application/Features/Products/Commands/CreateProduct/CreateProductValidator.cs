using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;


namespace Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150).WithMessage("Name length has to be betwean 1 and 150");

            RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must to be greater than 0")
            .Must(BeMaxTwoDec).WithMessage("Price has to have just two decimal");

            RuleFor(x => x.Quantity)
             .GreaterThanOrEqualTo(0).WithMessage("Quantity must to be equal or greater then 0")
             .LessThanOrEqualTo(100000000).WithMessage("Quantity can't be greater then 100000000");

            //^ for now i didn't use category cause we dont have any category in DB yet 
        }

        private bool BeMaxTwoDec(decimal value)
        {
            return Math.Round(value, 2) == value;
        }
    }
}