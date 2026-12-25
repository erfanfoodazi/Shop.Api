using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId, CancellationToken cancellationToken);

        Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken);

        Task<ICollection<Order>?> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);

        Task AddAsync(Order order, CancellationToken cancellationToken);
    }
}
