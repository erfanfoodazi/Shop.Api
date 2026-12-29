using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Features.Users.DTOs;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDto?> FindByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<bool> CheckPasswordAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default);

        Task<IList<string>> GetRolesAsync(
            int userId,
            CancellationToken cancellationToken = default);
    }
}
