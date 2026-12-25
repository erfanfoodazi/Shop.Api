using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using MediatR;

namespace Application.Features.Orders.Commands.OrderUpdate
{
    public record OrderUpdateCommand(
        int OrderId,
        int UserId,
        ICollection<OrderItemDto> Items
    ) : IRequest<OrderDto>;
}
