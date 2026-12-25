using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using MediatR;

namespace Application.Features.Carts.Queries.GetCartByUserId
{
    public record GetCartByUserIdQuery(int UserId) : IRequest<CartDto>;
}
