using ProductsApi.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductsApi.Infrastructure.Data.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetProductWithItemsAsync(int id);
        Task<(IEnumerable<Product> Products, int TotalCount)> GetPagedProductsAsync(int pageNumber, int pageSize, string? search);
    }
}
