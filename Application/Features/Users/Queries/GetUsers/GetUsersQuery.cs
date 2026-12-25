using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries.GetUsers
{
    public record GetUsersQuery(
        int PageNumber = 1,
        int PageSize = 10
    ) : IRequest<IEnumerable<UserDto>>;
}
