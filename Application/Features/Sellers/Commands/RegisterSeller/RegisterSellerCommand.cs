using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Sellers.DTOs;
using MediatR;

namespace Application.Features.Sellers.Commands.RegisterSeller
{
    public record RegisterSellerCommand(
        int UserId,
        string Name,
        string Email
    ) : IRequest<SellerDto>;
}
