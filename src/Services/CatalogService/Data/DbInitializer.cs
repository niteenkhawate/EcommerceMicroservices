using CatalogService.Entities;

namespace CatalogService.Data;

public static class DbInitializer
{
    public static void Seed(CatalogDbContext dbContext)
    {
        if (dbContext.Products.Any())
        {
            return;
        }

        var products = new List<Product>
        {
            new()
            {
                Name = "iPhone 16",
                Price = 999
            },

            new()
            {
                Name = "Gaming Laptop",
                Price = 1500
            },

            new()
            {
                Name = "Wireless Headphones",
                Price = 199
            }
        };

        dbContext.Products.AddRange(products);

        dbContext.SaveChanges();
    }
}