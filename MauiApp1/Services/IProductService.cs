using MauiApp1.Models;

namespace MauiApp1.Services;

public interface IProductService
{
    List<Product> GetAllProduct();
}