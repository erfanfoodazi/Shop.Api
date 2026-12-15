using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ShopDbContext _context;
        public CategoryRepository(ShopDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            await _context.Categories.AddAsync(category, cancellationToken);
        }
        public async Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken)
        {
            return await _context.Categories
            .FindAsync(new object[] { categoryId },
            cancellationToken);
        }
        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Categories.ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AnyAsync(c => c.Name == name, cancellationToken);
        }
    }
}