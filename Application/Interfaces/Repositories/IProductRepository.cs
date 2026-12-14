using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        public Task<Product?> GetByIdAsync(int id);
        public Task<IEnumerable<Product>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        public Task AddAsync(Product product);
    }
}