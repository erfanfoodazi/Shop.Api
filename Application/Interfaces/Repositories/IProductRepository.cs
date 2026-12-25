using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);
        public Task<IEnumerable<Product>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        public Task AddAsync(Product product, CancellationToken cancellationToken);
        public Task DeactivateProductAsync(int productId, CancellationToken cancellationToken);
        public Task ActivateProductAsync(int productId, CancellationToken cancellationToken);
        public Task IncreaseStockProductAsync(int productId, int quantity, CancellationToken cancellationToken);
        public Task DecreaseStockProductAsync(int productId, int quantity, CancellationToken cancellationToken);
        Task<ICollection<Product>?> GetProductsBySellerIdAsync(int sellerId, CancellationToken cancellationToken);
        public Task<IEnumerable<Product>> SearchAsync(
            string? searchTerm = null,
            int? categoryId = null,
            bool? isActive = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
    }
}