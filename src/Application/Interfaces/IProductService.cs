using ProductsApi.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductsApi.Application.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize, string? search);
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
        Task UpdateProductAsync(int id, UpdateProductDto dto);
        Task DeleteProductAsync(int id);
        Task<IEnumerable<ItemDto>> GetItemsByProductIdAsync(int productId);
    }
}
