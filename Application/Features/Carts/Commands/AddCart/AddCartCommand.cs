using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using MediatR;

namespace Application.Features.Carts.Commands.AddCart
{
    public record AddCartCommand(
        CartDto Cart,
        ICollection<CartItemDto> CartItems
    ) : IRequest<int>;
}