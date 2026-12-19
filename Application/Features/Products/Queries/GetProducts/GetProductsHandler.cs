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
            var products = await _unitOfWork.Products.SearchAsync(
                request.SearchTerm,
                request.CategoryId,
                request.IsActive,
                request.MinPrice,
                request.MaxPrice,
                request.PageNumber,
                request.PageSize,
                cancellationToken
            );

            return products.Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Price,
                p.Quantity,
                p.CategoryId,
                p.SellerId
            ));
        }
    }
}
