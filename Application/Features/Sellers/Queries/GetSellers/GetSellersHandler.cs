using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Sellers.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Sellers.Queries.GetSellers
{
    public class GetSellersHandler : IRequestHandler<GetSellersQuery, IEnumerable<SellerDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetSellersHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<SellerDto>> Handle(
            GetSellersQuery request,
            CancellationToken cancellationToken)
        {
            var sellers = await _unitOfWork.Sellers.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            return sellers.Select(s => new SellerDto(
                s.Id,
                s.UserId,
                s.Name,
                s.Email,
                s.IsActive
            ));
        }
    }
}
