using FluentValidation;

namespace Application.Features.Orders.Queries.GetOrders
{
    public class GetOrdersValidator : AbstractValidator<GetOrdersQuery>
    {
        public GetOrdersValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0).WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Page size must be greater than zero.")
                .LessThanOrEqualTo(100).WithMessage("Page size must be less than or equal to 100.");
        }
    }
}
