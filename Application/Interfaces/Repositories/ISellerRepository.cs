using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface ISellerRepository
    {
        Task AddAsync(Seller seller, CancellationToken cancellationToken);

        Task<Seller?> GetByIdAsync(
            int sellerId,
            CancellationToken cancellationToken);

        Task UpdateAsync(Seller seller, CancellationToken cancellationToken);
        Task RemoveAsync(int sellerId, CancellationToken cancellationToken);
        Task<Seller?> GetByUserIdAsync(int userId, CancellationToken cancellationToken);
        Task<ICollection<Seller>?> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);


    }
}