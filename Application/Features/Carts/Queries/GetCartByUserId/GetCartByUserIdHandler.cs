using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Carts.Queries.GetCartByUserId
{
    public class GetCartByUserIdHandler : IRequestHandler<GetCartByUserIdQuery, CartDto>
    {
        private readonly ICartRepository _cartRepository;
        public GetCartByUserIdHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public async Task<CartDto> Handle(GetCartByUserIdQuery query, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByUserIdAsync(query.UserId, cancellationToken);
            if (cart is null)
            {
                throw new KeyNotFoundException($"Cart for User Id :{query.UserId} not found");
            }
            return new CartDto(
                cart.Id,
                cart.UserId,
                cart.CreatedAt,
                cart.UpdatedAt,
                cart.Items.Select(i => new CartItemDto(i.Id, i.ProductId, i.Quantity)).ToList()
            );
        }
    }
}
