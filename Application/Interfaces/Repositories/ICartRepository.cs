using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(
            int userId,
            CancellationToken cancellationToken);

        Task<Cart?> GetByIdAsync(
            int cartId,
            CancellationToken cancellationToken);

        Task AddAsync(
            Cart cart,
            CancellationToken cancellationToken);

        Task UpdateAsync(
            Cart cart,
            CancellationToken cancellationToken);

        Task ClearAsync(
            int cartId,
            CancellationToken cancellationToken);
    }
}