using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Carts.Commands.ClearCart
{
    public record ClearCartCommand
    (
        int CartId
    ): IRequest<bool>;
}