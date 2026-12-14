using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Queries.GetProducts
{
    public record GetProductsQuery(
        int PageNumber,
        int PageSize
    ) : IRequest<IEnumerable<ProductDto>>;
}