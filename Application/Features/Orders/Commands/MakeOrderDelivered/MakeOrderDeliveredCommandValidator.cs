using FluentValidation;

namespace Application.Features.Orders.Commands.MakeOrderDelivered
{
    public class MakeOrderDeliveredCommandValidator : AbstractValidator<MakeOrderDeliveredCommand>
    {
        public MakeOrderDeliveredCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Order Id must be greater than zero.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User Id must be greater than zero.");
        }
    }
}
