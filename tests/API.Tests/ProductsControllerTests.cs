using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductsApi.Application.DTOs;
using ProductsApi.Infrastructure.Data;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace ProductsApi.API.Tests
{
    public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly SqliteConnection _sqliteConnection;

        public ProductsControllerTests(WebApplicationFactory<Program> factory)
        {
            _sqliteConnection = new SqliteConnection("DataSource=:memory:");
            _sqliteConnection.Open();

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");

                builder.ConfigureTestServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlite(_sqliteConnection);
                    });

                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                });
            });
        }

        [Fact]
        public async Task GetProducts_ReturnsSuccessStatusCode()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/products");

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<PagedResult<ProductDto>>();
            Assert.NotNull(result);
        }

        [Fact]
        public async Task CreateProduct_WhenUnauthenticated_ReturnsUnauthorized()
        {
            var client = _factory.CreateClient();
            var newProduct = new CreateProductDto { ProductName = "Unauthorized Product" };

            var response = await client.PostAsJsonAsync("/api/v1/products", newProduct);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task FullProductCrudCycle_WhenAuthenticated_Succeeds()
        {
            var client = _factory.CreateClient();

            var loginRequest = new LoginRequest { Username = "admin", Password = "AdminPass123!" };
            var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);
            loginResponse.EnsureSuccessStatusCode();
            
            var tokenResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
            Assert.NotNull(tokenResult);
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.AccessToken);

            var createDto = new CreateProductDto { ProductName = "Integration Laptop" };
            var createResponse = await client.PostAsJsonAsync("/api/v1/products", createDto);
            createResponse.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
            Assert.NotNull(createdProduct);
            Assert.True(createdProduct.Id > 0);
            Assert.Equal("Integration Laptop", createdProduct.ProductName);

            var productId = createdProduct.Id;

            var updateDto = new UpdateProductDto { ProductName = "Updated Integration Laptop" };
            var updateResponse = await client.PutAsJsonAsync($"/api/v1/products/{productId}", updateDto);
            updateResponse.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var getResponse = await client.GetAsync($"/api/v1/products/{productId}");
            getResponse.EnsureSuccessStatusCode();
            var product = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
            Assert.NotNull(product);
            Assert.Equal("Updated Integration Laptop", product.ProductName);

            var deleteResponse = await client.DeleteAsync($"/api/v1/products/{productId}");
            deleteResponse.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var getNotFoundResponse = await client.GetAsync($"/api/v1/products/{productId}");
            Assert.Equal(HttpStatusCode.NotFound, getNotFoundResponse.StatusCode);
        }

        public void Dispose()
        {
            _sqliteConnection.Close();
            _sqliteConnection.Dispose();
        }
    }
}
