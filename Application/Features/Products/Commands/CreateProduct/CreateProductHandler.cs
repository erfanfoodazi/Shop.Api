using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Application.Features.Products.Commands.CreateProduct;
using System.Numerics;
using Application.Interfaces;
using Domain.Models;
using Application.Interfaces.Repositories;
using Application.Features.Products.DTOs;
namespace Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private IUnitOfWork _unitOfWork;
        public CreateProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, cancellationToken);

            if(category is null)
            {
                throw new KeyNotFoundException($"Category with Id : {request.CategoryId} not found");
            }
                
            var product = new Product(
                request.Name,
                request.Price,
                request.Quantity,
                request.CategoryId,
                request.SellerId);
            product.Deactivate();
            await _unitOfWork.Products.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Quantity,
                product.CategoryId,
                product.SellerId);
        }
    }
}