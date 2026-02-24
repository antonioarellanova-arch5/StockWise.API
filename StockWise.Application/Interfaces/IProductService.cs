using StockWise.Application.DTOs.Product;
using StockWise.Domain.Entities;

namespace StockWise.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
        Task<ProductDto> UpdateProductAsync(int id, ProductUpdateDto dto);
        Task DeleteProductAsync(int id);
        Task<IEnumerable<ProductAutocompleteDto>> GetProductsBySupplierAsync(int supplierId);
    }
}


