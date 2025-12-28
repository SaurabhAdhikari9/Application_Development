using MauiApp1.DbContext;

namespace MauiApp1.Repositories;

public class ProductRepository : IProductRepository
{
    public List<Product> GetAllProduct()
    {
        var products = ApplicationDbCotext.Products.ToList();
        return products;
    }
}