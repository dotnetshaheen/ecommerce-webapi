using ECommerceWebApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApi.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Products.AnyAsync())
        {
            return; // DB has been seeded
        }

        var products = new List<Product>
        {
            new Product { Name = "iPhone 15 Pro", Description = "Latest Apple smartphone", Price = 999.99m, Stock = 50 },
            new Product { Name = "Samsung Galaxy S24", Description = "Flagship Android phone", Price = 899.99m, Stock = 40 },
            new Product { Name = "MacBook Pro M3", Description = "Powerful laptop for professionals", Price = 1999.99m, Stock = 20 },
            new Product { Name = "Sony WH-1000XM5", Description = "Industry leading noise canceling headphones", Price = 349.99m, Stock = 100 },
            new Product { Name = "Logitech MX Master 3S", Description = "Advanced wireless mouse", Price = 99.00m, Stock = 200 }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
