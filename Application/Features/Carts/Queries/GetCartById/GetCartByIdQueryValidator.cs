using FluentValidation;

namespace Application.Features.Carts.Queries.GetCartById
{
    public class GetCartByIdQueryValidator : AbstractValidator<GetCartByIdQuery>
    {
        public GetCartByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Cart Id must be greater than zero.");
        }
    }
}
