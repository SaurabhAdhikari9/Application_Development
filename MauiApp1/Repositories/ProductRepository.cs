using MauiApp1.DbContext;
using MauiApp1.Models;

namespace MauiApp1.Repositories;

public class ProductRepository : IProductRepository
{
    public List<Product> GetAllProduct()
    {
        var products = ApplicationDbCotext.Products.ToList();
        return products;
    }
}