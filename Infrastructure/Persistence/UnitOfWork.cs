using System.Threading.Tasks;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
namespace Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShopDbContext _context;
        private IProductRepository? _products;
        private ICategoryRepository? _categories;
        private IUserRepository? _users;
        private ISellerRepository? _sellers;
        private ICartRepository? _carts; 
        private IOrderRepository? _orders;

        public UnitOfWork(ShopDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products =>
            _products ??= new ProductRepository(_context);

        public ICategoryRepository Categories =>
            _categories ??= new CategoryRepository(_context);

        public IUserRepository Users =>
            _users ??= new UserRepository(_context);

        public ISellerRepository Sellers =>
            _sellers ??= new SellerRepository(_context); 

        public ICartRepository Carts =>
            _carts ??= new CartRepository(_context);

        public IOrderRepository Orders =>
            _orders ??= new OrderRepository(_context);

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

    }
}
