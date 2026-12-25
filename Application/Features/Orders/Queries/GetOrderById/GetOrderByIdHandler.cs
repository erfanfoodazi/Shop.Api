using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Orders.Queries.GetOrderById
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        public GetOrderByIdHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task<OrderDto> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(query.Id, cancellationToken);
            if (order is null)
            {
                throw new KeyNotFoundException($"Order with Id :{query.Id} not found");
            }
            return new OrderDto(
                order.Id,
                order.UserId,
                order.TotalPrice,
                (int)order.Status,
                order.CreatedAt,
                order.Items.Select(i => new OrderItemDto(
                    i.Id,
                    i.ProductId,
                    i.ProductName,
                    i.UnitPrice,
                    i.Quantity
                )).ToList()
            );
        }
    }
}
