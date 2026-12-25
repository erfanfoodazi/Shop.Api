using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Carts.Queries.GetCartById
{
    public class GetCartByIdHandler : IRequestHandler<GetCartByIdQuery, CartDto>
    {
        private readonly ICartRepository _cartRepository;
        public GetCartByIdHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public async Task<CartDto> Handle(GetCartByIdQuery query, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByIdAsync(query.Id, cancellationToken);
            if (cart is null)
            {
                throw new KeyNotFoundException($"Cart with Id :{query.Id} not found");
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
