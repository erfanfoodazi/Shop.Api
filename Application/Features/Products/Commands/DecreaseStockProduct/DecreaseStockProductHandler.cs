using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Products.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Products.Commands.DecreaseStockProduct
{
    public class DecreaseStockProductHandler : IRequestHandler<DecreaseStockProductCommand, ProductDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DecreaseStockProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ProductDto> Handle(DecreaseStockProductCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.Products.DecreaseStockProductAsync(command.productId, command.quantity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var product = await _unitOfWork.Products.GetByIdAsync(command.productId, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product with Id: {command.productId} not found.");
            }

            if (product.SellerId != command.sellerId)
            {
                throw new ForbiddenException("You are not the owner of this product.");
            }

            return new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Quantity,
                product.CategoryId,
                product.SellerId
            );
        }
    }
}
