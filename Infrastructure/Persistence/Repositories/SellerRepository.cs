using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.RP;

namespace Infrastructure.Persistence.Repositories
{
    public class SellerRepository : ISellerRepository
    {
        private readonly ShopDbContext _context;
        public SellerRepository(ShopDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Seller seller, CancellationToken cancellationToken)
        {
            await _context.Sellers.AddAsync(seller, cancellationToken);
        }

        public async Task<ICollection<Seller>?> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return await _context.Sellers
            .OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        }

        public Task<Seller?> GetByIdAsync(int sellerId, CancellationToken cancellationToken)
        {
            return _context.Sellers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == sellerId, cancellationToken);
        }

        public async Task<Seller?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId,
                cancellationToken);
        }

        public async Task RemoveAsync(int sellerId, CancellationToken cancellationToken)
        {
            var seller = await _context.Sellers.FindAsync(new object[] { sellerId }, cancellationToken);
            if (seller is null)
                throw new KeyNotFoundException($"Seller with Id {sellerId} not found");

            _context.Sellers.Remove(seller);
        }

        public async Task UpdateAsync(Seller seller, CancellationToken cancellationToken)
        {
            _context.Sellers.Update(seller);
            await Task.CompletedTask;
        }
    }
}