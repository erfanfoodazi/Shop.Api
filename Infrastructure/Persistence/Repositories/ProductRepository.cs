using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ShopDbContext _context;

        public ProductRepository(ShopDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            return await _context.Products
            .OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(product, cancellationToken);
        }

        public async Task DeactivateProductAsync(int productId, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FindAsync(new object[] { productId }, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product Not found Id : {productId}");
            }
            product.Deactivate();

        }

        public async Task ActivateProductAsync(int productId, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FindAsync(new object[] { productId }, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product Not found Id : {productId}");
            }
            product.Activate();
        }

        public async Task IncreaseStockProductAsync(int productId, int quantity, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FindAsync(new object[] { productId }, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product Not found Id : {productId}");
            }
            product.IncreaseStock(quantity);
        }
        public async Task DecreaseStockProductAsync(int productId, int quantity, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FindAsync(new object[] { productId }, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product Not found Id : {productId}");
            }
            product.DecreaseStock(quantity);
        }

        public async Task<IEnumerable<Product>> SearchAsync(
            string? searchTerm = null,
            int? categoryId = null,
            bool? isActive = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => EF.Functions.Like(p.Name, $"%{searchTerm}%"));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(p => p.IsActive == isActive.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            return await query
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        } 
        public async Task<ICollection<Product>?> GetProductsBySellerIdAsync(int sellerId, CancellationToken cancellationToken)
        {
            return await _context.Products
            .AsNoTracking()
            .Where(p => p.SellerId == sellerId)
            .ToListAsync();
        }       
    }
}