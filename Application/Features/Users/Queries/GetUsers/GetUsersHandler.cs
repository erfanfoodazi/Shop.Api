using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Users.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Users.Queries.GetUsers
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetUsersHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<UserDto>> Handle(
            GetUsersQuery request,
            CancellationToken cancellationToken)
        {
            var users = await _unitOfWork.Users.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            return users.Select(u => new UserDto(
                u.Id,
                u.UserName,
                u.Email,
                u.CreatedAt,
                u.IsActive
            ));
        }
    }
}
