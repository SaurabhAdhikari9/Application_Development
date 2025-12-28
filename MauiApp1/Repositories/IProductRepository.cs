using MauiApp1.Models;

namespace MauiApp1.Repositories;

public interface IProductRepository
{
    List<Product> GetAllProduct();
}