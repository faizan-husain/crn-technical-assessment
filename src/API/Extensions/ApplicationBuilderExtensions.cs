using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductsApi.API.Middleware;
using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductsApi.API.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }

        public static void MigrateAndSeedDatabase(this IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
            var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            try
            {
                if (context.Database.IsSqlite())
                {
                    context.Database.EnsureCreated();
                }
                else
                {
                    context.Database.Migrate();
                }

                if (!context.Products.Any())
                {
                    var products = new List<Product>
                    {
                        new Product
                        {
                            ProductName = "Laptop",
                            CreatedBy = "Seed",
                            CreatedOn = DateTime.UtcNow,
                            Items = new List<Item>
                            {
                                new Item { Quantity = 10 },
                                new Item { Quantity = 5 }
                            }
                        },
                        new Product
                        {
                            ProductName = "Smartphone",
                            CreatedBy = "Seed",
                            CreatedOn = DateTime.UtcNow,
                            Items = new List<Item>
                            {
                                new Item { Quantity = 50 }
                            }
                        },
                        new Product
                        {
                            ProductName = "Headphones",
                            CreatedBy = "Seed",
                            CreatedOn = DateTime.UtcNow,
                            Items = new List<Item>
                            {
                                new Item { Quantity = 100 },
                                new Item { Quantity = 20 }
                            }
                        }
                    };

                    context.Products.AddRange(products);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during database migration/seeding: {ex.Message}");
                throw;
            }
        }
    }
}
