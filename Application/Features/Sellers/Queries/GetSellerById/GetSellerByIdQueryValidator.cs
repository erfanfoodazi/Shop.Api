using FluentValidation;

namespace Application.Features.Sellers.Queries.GetSellerById
{
    public class GetSellerByIdQueryValidator : AbstractValidator<GetSellerByIdQuery>
    {
        public GetSellerByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Seller Id must be greater than zero.");
        }
    }
}
