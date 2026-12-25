using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Carts.DTOs;
using MediatR;

namespace Application.Features.Carts.Queries.GetCartById
{
    public record GetCartByIdQuery(int Id) : IRequest<CartDto>;
}
