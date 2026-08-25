using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data.Repositories;
using System.Threading.Tasks;

namespace ProductsApi.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IProductRepository? _products;
        private IRepository<Item>? _items;
        private IRepository<RefreshToken>? _refreshTokens;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IRepository<Item> Items => _items ??= new Repository<Item>(_context);
        public IRepository<RefreshToken> RefreshTokens => _refreshTokens ??= new Repository<RefreshToken>(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
