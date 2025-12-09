using StockWise.Domain.Entities;

namespace StockWise.Application.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> CreateProductAsync(Product newProduct);
        Task<Product?> UpdateProductAsync(Product updatedProduct);
        Task<bool> DeleteProductAsync(int id);
    }
}


