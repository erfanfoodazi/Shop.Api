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
        int PageNumber = 1,
        int PageSize = 10,
        string? SearchTerm = null,
        int? CategoryId = null,
        bool? IsActive = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null
    ) : IRequest<IEnumerable<ProductDto>>;
}