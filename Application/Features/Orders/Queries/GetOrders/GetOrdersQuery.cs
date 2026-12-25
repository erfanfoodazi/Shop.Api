using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using MediatR;

namespace Application.Features.Orders.Queries.GetOrders
{
    public record GetOrdersQuery(
        int PageNumber = 1,
        int PageSize = 10
    ) : IRequest<IEnumerable<OrderDto>>;
}
