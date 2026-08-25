using ProductsApi.Application.DTOs;
using System.Threading.Tasks;

namespace ProductsApi.Application.Interfaces
{
    public interface IItemService
    {
        Task<ItemDto> GetItemByIdAsync(int id);
        Task<ItemDto> CreateItemAsync(CreateItemDto dto);
        Task UpdateItemAsync(int id, UpdateItemDto dto);
        Task DeleteItemAsync(int id);
    }
}
