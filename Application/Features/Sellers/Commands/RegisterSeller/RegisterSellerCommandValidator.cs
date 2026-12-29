using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Sellers.Commands.RegisterSeller
{
    public class RegisterSellerCommandValidator : AbstractValidator<RegisterSellerCommand>
    {
        public RegisterSellerCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Seller name is required.")
                .MinimumLength(3).WithMessage("Seller name must be at least 3 characters.")
                .MaximumLength(150).WithMessage("Seller name must not exceed 150 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not a valid email address.")
                .MaximumLength(200).WithMessage("Email must not exceed 200 characters.");
        }
    }
}
