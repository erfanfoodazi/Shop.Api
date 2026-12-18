
using FluentValidation;

namespace Application.Features.Products.Queries.GetProducts
{
    public class GetProductsValidator : AbstractValidator<GetProductsQuery>
    {
        public GetProductsValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0).WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Page size must be greater than zero.");

            RuleFor(x => x.PageSize)
                .LessThanOrEqualTo(100).WithMessage("Page size must be less than or equal to 100.");

            RuleFor(x => x.MinPrice)
                .LessThanOrEqualTo(x => x.MaxPrice)
                .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
                .WithMessage("Min price must be less than or equal to max price.");
        }
    }
}