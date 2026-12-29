using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Sellers.DTOs;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Features.Sellers.Commands.RegisterSeller
{
    public class RegisterSellerCommandHandler : IRequestHandler<RegisterSellerCommand, SellerDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegisterSellerCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SellerDto> Handle(RegisterSellerCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
            {
                throw new KeyNotFoundException($"User with Id :{request.UserId} not found");
            }

            var existingSeller = await _unitOfWork.Sellers.GetByUserIdAsync(request.UserId, cancellationToken);
            if (existingSeller is not null)
            {
                throw new ConflictException($"User with Id {request.UserId} is already registered as a seller.");
            }

            var seller = new Seller(
                request.UserId,
                request.Name,
                request.Email
            );

            await _unitOfWork.Sellers.AddAsync(seller, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
