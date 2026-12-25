using System.Threading.Tasks;
using Application.Interfaces.Repositories;

namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        IUserRepository Users { get; }
        ISellerRepository Sellers { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
