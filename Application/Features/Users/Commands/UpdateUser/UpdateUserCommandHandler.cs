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

namespace Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);
            if (user is null)
            {
                throw new KeyNotFoundException($"User with Id :{request.Id} not found");
            }

            var existingByEmail = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
            if (existingByEmail is not null && existingByEmail.Id != request.Id)
            {
                throw new ConflictException($"User with email {request.Email} already exists.");
            }

            var existingByUserName = await _unitOfWork.Users.GetByUserNameAsync(request.UserName, cancellationToken);
            if (existingByUserName is not null && existingByUserName.Id != request.Id)
            {
                throw new ConflictException($"User with user name {request.UserName} already exists.");
            }

            user.ChangeUserName(request.UserName);
            user.ChangeEmail(request.Email);

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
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
