using Domain.Models;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);
    Task<Product> GetProductAsync(int id);
    Task<List<Product>> GetProductsAsync();
}
