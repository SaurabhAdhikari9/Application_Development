using MauiApp1.Models;
using MauiApp1.Repositories;

namespace MauiApp1.Services;

public class ProductService : IProductService
{
    private IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
     _productRepository = productRepository;   
    }
    public List<Product> GetAllProduct()
    {
        var products = _productRepository.GetAllProduct();
        return products;
    }
}