using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using Application.Features.Users.Queries.GetUserById;
using MediatR;

namespace Application.Features.Orders.Commands.AddOrder
{
    public record AddOrderCommand(
        int userId,
        ICollection<OrderItemDto> Items
    ): IRequest<OrderDto>;
}