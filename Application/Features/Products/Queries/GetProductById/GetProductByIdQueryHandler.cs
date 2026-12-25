using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Products.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductDto> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(query.Id, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product with Id :{query.Id} not found");
            }
            return new ProductDto(product.Id, product.Name, product.Price, product.Quantity, product.CategoryId, product.SellerId);
        }
    }
}