using FluentValidation;

namespace Application.Features.Orders.Commands.MakeOrderShip
{
    public class MakeOrderShipCommandValidator : AbstractValidator<MakeOrderShipCommand>
    {
        public MakeOrderShipCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Order Id must be greater than zero.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");
        }
    }
}
