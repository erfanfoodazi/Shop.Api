using System.Threading.Tasks;
using Application.Interfaces.Repositories;

namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
