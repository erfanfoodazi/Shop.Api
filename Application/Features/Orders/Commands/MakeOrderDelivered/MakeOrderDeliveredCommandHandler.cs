using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.Orders.Commands.MakeOrderDelivered
{
    public class MakeOrderDeliveredCommandHandler : IRequestHandler<MakeOrderDeliveredCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public MakeOrderDeliveredCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(MakeOrderDeliveredCommand request, CancellationToken cancellationToken)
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

            order.Deliver();

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
