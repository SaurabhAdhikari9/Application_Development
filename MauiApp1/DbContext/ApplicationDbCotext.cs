using MauiApp1.Models;

namespace MauiApp1.DbContext;

public static class ApplicationDbCotext
{
    public static List<Product> Products = new List<Product>()
    {
        new Product
        {
            Id = 1,
            Name = "Apple",
            Price = 100,
        }
    };
}