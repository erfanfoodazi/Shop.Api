using FluentValidation;

namespace Application.Features.Carts.Queries.GetCartByUserId
{
    public class GetCartByUserIdQueryValidator : AbstractValidator<GetCartByUserIdQuery>
    {
        public GetCartByUserIdQueryValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");
        }
    }
}
