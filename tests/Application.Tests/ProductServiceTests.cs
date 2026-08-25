using AutoMapper;
using Moq;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Services;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Exceptions;
using ProductsApi.Infrastructure.Data;
using ProductsApi.Infrastructure.Data.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ProductsApi.Application.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockMapper = new Mock<IMapper>();
            _service = new ProductService(_mockUow.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductExists_ReturnsProductDto()
        {
            var productId = 1;
            var product = new Product { Id = productId, ProductName = "Test Product" };
            var productDto = new ProductDto { Id = productId, ProductName = "Test Product" };

            _mockUow.Setup(u => u.Products.GetProductWithItemsAsync(productId))
                .ReturnsAsync(product);
            _mockMapper.Setup(m => m.Map<ProductDto>(product))
                .Returns(productDto);

            var result = await _service.GetProductByIdAsync(productId);

            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            Assert.Equal("Test Product", result.ProductName);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            var productId = 1;
            _mockUow.Setup(u => u.Products.GetProductWithItemsAsync(productId))
                .ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetProductByIdAsync(productId));
        }

        [Fact]
        public async Task CreateProductAsync_AddsProductToRepository()
        {
            var createDto = new CreateProductDto { ProductName = "New Product" };
            var product = new Product { ProductName = "New Product" };
            var productDto = new ProductDto { Id = 1, ProductName = "New Product" };

            _mockMapper.Setup(m => m.Map<Product>(createDto)).Returns(product);
            _mockUow.Setup(u => u.Products.AddAsync(product)).Returns(Task.CompletedTask);
            _mockUow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);

            var result = await _service.CreateProductAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            _mockUow.Verify(u => u.Products.AddAsync(product), Times.Once);
            _mockUow.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_WhenProductExists_UpdatesProductName()
        {
            var productId = 1;
            var updateDto = new UpdateProductDto { ProductName = "Updated Product" };
            var product = new Product { Id = productId, ProductName = "Old Product" };

            _mockUow.Setup(u => u.Products.GetByIdAsync(productId)).ReturnsAsync(product);
            _mockMapper.Setup(m => m.Map(updateDto, product)).Callback<UpdateProductDto, Product>((src, dest) => { dest.ProductName = src.ProductName; });
            _mockUow.Setup(u => u.Products.Update(product));
            _mockUow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            await _service.UpdateProductAsync(productId, updateDto);

            Assert.Equal("Updated Product", product.ProductName);
            _mockUow.Verify(u => u.Products.Update(product), Times.Once);
            _mockUow.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            var productId = 1;
            var updateDto = new UpdateProductDto { ProductName = "Updated Product" };
            _mockUow.Setup(u => u.Products.GetByIdAsync(productId)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateProductAsync(productId, updateDto));
        }

        [Fact]
        public async Task DeleteProductAsync_WhenProductExists_DeletesProductAndItems()
        {
            var productId = 1;
            var item = new Item { Id = 10, ProductId = productId, Quantity = 5 };
            var product = new Product 
            { 
                Id = productId, 
                ProductName = "ToDelete",
                Items = new List<Item> { item }
            };

            _mockUow.Setup(u => u.Products.GetProductWithItemsAsync(productId)).ReturnsAsync(product);
            _mockUow.Setup(u => u.Items.Delete(item));
            _mockUow.Setup(u => u.Products.Delete(product));
            _mockUow.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            await _service.DeleteProductAsync(productId);

            _mockUow.Verify(u => u.Items.Delete(item), Times.Once);
            _mockUow.Verify(u => u.Products.Delete(product), Times.Once);
            _mockUow.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteProductAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            var productId = 1;
            _mockUow.Setup(u => u.Products.GetProductWithItemsAsync(productId)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteProductAsync(productId));
        }
    }
}
