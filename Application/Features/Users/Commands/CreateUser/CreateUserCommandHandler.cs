using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Features.Users.DTOs;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var existingByEmail = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
            if (existingByEmail is not null)
            {
                throw new ConflictException($"User with email {request.Email} already exists.");
            }

            var existingByUserName = await _unitOfWork.Users.GetByUserNameAsync(request.UserName, cancellationToken);
            if (existingByUserName is not null)
            {
                throw new ConflictException($"User with user name {request.UserName} already exists.");
            }

            var user = new User(request.UserName, request.Email);

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new UserDto(
                user.Id,
                user.UserName,
                user.Email,
                user.CreatedAt,
                user.IsActive
            );
        }
    }
}
