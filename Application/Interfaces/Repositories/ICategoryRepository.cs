using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        public Task AddAsync(Category category, CancellationToken cancellationToken);
        public Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken);
        public Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken);
        public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
    }
}