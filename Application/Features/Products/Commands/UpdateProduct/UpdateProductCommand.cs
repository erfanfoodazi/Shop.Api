using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(
        int productId,
        string Name,
        decimal Price,
        int CategoryId,
        int SellerId
    ) : IRequest<ProductDto>;
}