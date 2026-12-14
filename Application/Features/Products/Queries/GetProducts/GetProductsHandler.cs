using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.Features.Products.DTOs;
using MediatR;

namespace Application.Features.Products.Queries.GetProducts
{
    public class GetProductsHandler : IRequestHandler<GetProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductDto>> Handle(
            GetProductsQuery request,
            CancellationToken cancellationToken)
        {
            if (request.PageNumber <= 0 || request.PageSize <= 0)
            {
                throw new ArgumentException("Page number and page size must be greater than zero.");
            }

            var products = await _unitOfWork.Products.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken
            );

            return products.Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Price,
                p.Quantity,
                p.CategoryId
            ));
        }
    }
}
