using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Commands.DeactivateProduct
{
    public record DeactivateProductCommand(int productId, int sellerId) : IRequest<ProductDto>;
}
