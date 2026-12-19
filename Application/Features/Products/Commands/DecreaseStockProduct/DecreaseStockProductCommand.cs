using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Commands.DecreaseStockProduct
{
    public record DecreaseStockProductCommand(int productId, int quantity, int sellerId) : IRequest<ProductDto>;
}
