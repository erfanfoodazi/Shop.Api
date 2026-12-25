using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Sellers.DTOs;
using MediatR;

namespace Application.Features.Sellers.Queries.GetSellerById
{
    public record GetSellerByIdQuery(int Id) : IRequest<SellerDto>;
}
