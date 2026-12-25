using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Models;
using MediatR;
using MediatR.Pipeline;

namespace Application.Features.Carts.Commands.AddCart
{
    public class AddCartCommandHandler : IRequestHandler<AddCartCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public AddCartCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<int> Handle(AddCartCommand request, CancellationToken cancellationToken)
        {
            if (request.Cart is null)
                throw new ArgumentException($"The cart is Empty");

            var cart = new Cart(request.Cart.UserId);

            if (!(request.CartItems is null))
            {
                foreach (var item in request.CartItems)
                    cart.AddItem(item.ProductId, item.Quantity);
            }

            await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return cart.Id;
        }
    }
}