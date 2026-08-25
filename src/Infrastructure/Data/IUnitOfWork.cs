using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data.Repositories;
using System;
using System.Threading.Tasks;

namespace ProductsApi.Infrastructure.Data
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IRepository<Item> Items { get; }
        IRepository<RefreshToken> RefreshTokens { get; }
        Task<int> CompleteAsync();
    }
}
