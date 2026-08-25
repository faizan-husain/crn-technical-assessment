using AutoMapper;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Exceptions;
using ProductsApi.Infrastructure.Data;
using System.Threading.Tasks;

namespace ProductsApi.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ItemDto> GetItemByIdAsync(int id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item with ID {id} was not found.");
            }
            return _mapper.Map<ItemDto>(item);
        }

        public async Task<ItemDto> CreateItemAsync(CreateItemDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {dto.ProductId} was not found.");
            }

            var item = _mapper.Map<Item>(dto);
            await _unitOfWork.Items.AddAsync(item);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ItemDto>(item);
        }

        public async Task UpdateItemAsync(int id, UpdateItemDto dto)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item with ID {id} was not found.");
            }

            item.Quantity = dto.Quantity;
            _unitOfWork.Items.Update(item);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item with ID {id} was not found.");
            }

            _unitOfWork.Items.Delete(item);
            await _unitOfWork.CompleteAsync();
        }
    }
}
