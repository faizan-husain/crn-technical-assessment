using AutoMapper;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Exceptions;
using ProductsApi.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductsApi.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResult<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize, string? search)
        {
            if (pageSize > 100) pageSize = 100;
            if (pageSize <= 0) pageSize = 20;
            if (pageNumber <= 0) pageNumber = 1;

            var (products, totalCount) = await _unitOfWork.Products.GetPagedProductsAsync(pageNumber, pageSize, search);
            var dtos = _mapper.Map<List<ProductDto>>(products);
            return new PagedResult<ProductDto>(dtos, totalCount, pageNumber, pageSize);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ProductDto>(product);
        }

        public async Task UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            _mapper.Map(dto, product);
            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            // Remove associated items first
            foreach (var item in product.Items)
            {
                _unitOfWork.Items.Delete(item);
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<ItemDto>> GetItemsByProductIdAsync(int productId)
        {
            var product = await _unitOfWork.Products.GetProductWithItemsAsync(productId);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {productId} was not found.");
            }
            return _mapper.Map<List<ItemDto>>(product.Items);
        }
    }
}
