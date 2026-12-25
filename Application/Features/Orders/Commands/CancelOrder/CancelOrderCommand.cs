using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Orders.Commands.CancelOrder
{
    public record CancelOrderCommand(int OrderId, int UserId) : IRequest<bool>;
}
