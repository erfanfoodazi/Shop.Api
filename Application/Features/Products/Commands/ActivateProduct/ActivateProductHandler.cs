using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Products.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Products.Commands.ActivateProduct
{
    public class ActivateProductHandler : IRequestHandler<ActivateProductCommand, ProductDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ActivateProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ProductDto> Handle(ActivateProductCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.Products.ActivateProductAsync(command.productId, cancellationToken);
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
