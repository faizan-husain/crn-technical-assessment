using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data;
using ProductsApi.Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ProductsApi.Infrastructure.Tests
{
    public class ProductRepositoryTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<ApplicationDbContext> _options;

        public ProductRepositoryTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            _options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new ApplicationDbContext(_options);
            context.Database.EnsureCreated();
        }

        [Fact]
        public async Task GetPagedProductsAsync_FiltersBySearchString()
        {
            using (var context = new ApplicationDbContext(_options))
            {
                context.Products.AddRange(new List<Product>
                {
                    new Product { ProductName = "Apple", CreatedBy = "Test", CreatedOn = DateTime.UtcNow },
                    new Product { ProductName = "Banana", CreatedBy = "Test", CreatedOn = DateTime.UtcNow },
                    new Product { ProductName = "Apricot", CreatedBy = "Test", CreatedOn = DateTime.UtcNow }
                });
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(_options))
            {
                var repo = new ProductRepository(context);
                var (products, totalCount) = await repo.GetPagedProductsAsync(1, 10, "Ap");

                Assert.Equal(2, totalCount);
                var list = new List<Product>(products);
                Assert.Contains(list, p => p.ProductName == "Apple");
                Assert.Contains(list, p => p.ProductName == "Apricot");
                Assert.DoesNotContain(list, p => p.ProductName == "Banana");
            }
        }

        public void Dispose()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }
}
