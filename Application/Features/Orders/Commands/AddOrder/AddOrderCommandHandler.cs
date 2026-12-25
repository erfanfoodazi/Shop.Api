using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using Application.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.Orders.Commands.AddOrder
{
    public class AddOrderCommandHandler : IRequestHandler<AddOrderCommand, OrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public AddOrderCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<OrderDto> Handle(AddOrderCommand request, CancellationToken cancellationToken)
        {
            if (request.Items is null || !request.Items.Any())
            {
                throw new InvalidOperationException("Order must have at least one item.");
            }

            var order = new Order(request.userId);
            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // order.Id is now populated by the database
            foreach (var itemDto in request.Items)
            {
                var item = new OrderItem(
                    order.Id,
                    itemDto.ProductId,
                    itemDto.ProductName,
                    itemDto.UnitPrice,
                    itemDto.Quantity);
                order.AddItem(item);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
                    i.Quantity)).ToList());
        }
    }
}
