using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Carts.DTOs;
using Application.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.Carts.Commands.UpdateCart
{
    public class UpdateCartCommandHandler : IRequestHandler<UpdateCartCommand, CartDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateCartCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<CartDto> Handle(UpdateCartCommand request, CancellationToken cancellationToken)
        {
            if (request.Cart is null)
                throw new ArgumentNullException(nameof(request.Cart));

            var cart = await _unitOfWork.Carts.GetByIdAsync(request.Cart.Id, cancellationToken);
            if (cart is null)
                throw new KeyNotFoundException($"Cart with Id : {request.Cart.Id} not found");

            if (cart.UserId != request.Cart.UserId)
                throw new ForbiddenException("You are not the owner of this cart");

            // Build updated cart with new items
            var updatedCart = new Cart(request.Cart.UserId);
            updatedCart.SetCreatedAt(cart.CreatedAt);
            updatedCart.SetUpdateAt(DateTime.UtcNow);

            if (request.Items is not null)
            {
                foreach (var item in request.Items)
                {
                    updatedCart.AddItem(item.ProductId, item.Quantity);
                }
            }

            await _unitOfWork.Carts.UpdateAsync(cart, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var savedCart = await _unitOfWork.Carts.GetByIdAsync(updatedCart.Id, cancellationToken);

            if (savedCart is null)
                throw new Exception($"Error, Cant find the Cart");

            return new CartDto(
                savedCart.Id,
                savedCart.UserId,
                savedCart.CreatedAt,
                savedCart.UpdatedAt,
                savedCart.Items.Select(i => new CartItemDto(i.Id, i.ProductId, i.Quantity)).ToList()
   );
        }
    }
}