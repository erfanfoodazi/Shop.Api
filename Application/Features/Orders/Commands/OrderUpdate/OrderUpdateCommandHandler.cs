using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Orders.DTOs;
using Application.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.Orders.Commands.OrderUpdate
{
    public class OrderUpdateCommandHandler : IRequestHandler<OrderUpdateCommand, OrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderUpdateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<OrderDto> Handle(OrderUpdateCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
            if (order is null)
            {
                throw new KeyNotFoundException($"Order with Id :{request.OrderId} not found");
            }

            if (order.UserId != request.UserId)
            {
                throw new ForbiddenException("You are not the owner of this order.");
            }

            // Get existing product IDs in the order
            var existingProductIds = order.Items.Select(i => i.ProductId).ToHashSet();

            // Get new product IDs from request
            var newProductIds = (request.Items ?? new List<OrderItemDto>())
                .Select(i => i.ProductId)
                .ToHashSet();

            // Remove items that are in the order but not in the new list
            var itemsToRemove = order.Items
                .Where(i => !newProductIds.Contains(i.ProductId))
                .Select(i => i.Id)
                .ToList();

            foreach (var itemId in itemsToRemove)
            {
                order.RemoveItem(itemId);
            }

            // Add items that are in the new list but not in the order
            var itemsToAdd = (request.Items ?? new List<OrderItemDto>())
                .Where(i => !existingProductIds.Contains(i.ProductId));

            foreach (var itemDto in itemsToAdd)
            {
                var item = new OrderItem(
                    order.Id,
                    itemDto.ProductId,
                    itemDto.ProductName,
                    itemDto.UnitPrice,
                    itemDto.Quantity);
                order.AddItem(item);
            }

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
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
