using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using MediatR;

namespace Application.Features.Carts.Commands.UpdateCart
{
    public record UpdateCartCommand
    (
        CartDto Cart,
        ICollection<CartItemDto> Items
    ) : IRequest<CartDto>;
}