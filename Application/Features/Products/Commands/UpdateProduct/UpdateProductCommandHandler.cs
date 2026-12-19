using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Products.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ProductDto> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(command.productId, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product With Id: {command.productId} Not Found ");
            }

            if (product.SellerId != command.SellerId)
            {
                throw new ForbiddenException("You are not the owner of this product.");
            }

            var newCategory = await _unitOfWork.Categories.GetByIdAsync(command.CategoryId, cancellationToken);
            if (newCategory is null)
            {
                throw new KeyNotFoundException($"Category With Id: {command.CategoryId} Not Found ");
            }
            if (!newCategory.IsActive)
                throw new InvalidOperationException(
                    "Cannot assign an inactive category.");
            product.ChangeName(command.Name);
            product.ChangePrice(command.Price);
            product.ChangeCategory(command.CategoryId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ProductDto(product.Id,
            product.Name,
            product.Price,
            product.Quantity,
            product.CategoryId,
            product.SellerId);

        }
    }
}