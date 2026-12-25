using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Users.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Users.Queries.GetUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        private readonly IUserRepository _userRepository;
        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<UserDto> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(query.Id, cancellationToken);
            if (user is null)
            {
                throw new KeyNotFoundException($"User with Id :{query.Id} not found");
            }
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
