using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Commands.UpdateUser
{
    public record UpdateUserCommand(
        int Id,
        string UserName,
        string Email
    ) : IRequest<UserDto>;
}
