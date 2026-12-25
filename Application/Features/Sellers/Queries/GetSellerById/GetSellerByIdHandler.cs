using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Sellers.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Sellers.Queries.GetSellerById
{
    public class GetSellerByIdHandler : IRequestHandler<GetSellerByIdQuery, SellerDto>
    {
        private readonly ISellerRepository _sellerRepository;
        public GetSellerByIdHandler(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }
        public async Task<SellerDto> Handle(GetSellerByIdQuery query, CancellationToken cancellationToken)
        {
            var seller = await _sellerRepository.GetByIdAsync(query.Id, cancellationToken);
            if (seller is null)
            {
                throw new KeyNotFoundException($"Seller with Id :{query.Id} not found");
            }
            return new SellerDto(
                seller.Id,
                seller.UserId,
                seller.Name,
                seller.Email,
                seller.IsActive
            );
        }
    }
}
