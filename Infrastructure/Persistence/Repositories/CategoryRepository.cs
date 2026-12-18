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

        public async Task<IEnumerable<Category>> SearchAsync(
            string? searchTerm = null,
            bool? isActive = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => EF.Functions.Like(c.Name, $"%{searchTerm}%"));
            }

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            return await query
                .OrderBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

       
        public async Task ActivateCategoryAsync(int categoryId, CancellationToken cancellationToken)
        {
            var category = await _context.Categories.FindAsync(new object[] { categoryId }, cancellationToken);
            if (category is null)
                throw new KeyNotFoundException($"Category Not Found , Id : {categoryId}");
            category.Activate();
        }
        public async Task DeactivateCategoryAsync(int categoryId, CancellationToken cancellationToken)
        {
            var category = await _context.Categories.FindAsync(new object[] { categoryId }, cancellationToken);
            if (category is null)
                throw new KeyNotFoundException($"Category Not Found , Id : {categoryId}");
            category.Deactivate();
        }
    }
}