using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Sellers.DTOs;
using MediatR;

namespace Application.Features.Sellers.Queries.GetSellers
{
    public record GetSellersQuery(
        int PageNumber = 1,
        int PageSize = 10
    ) : IRequest<IEnumerable<SellerDto>>;
}
