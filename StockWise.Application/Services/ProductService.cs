using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product> CreateProductAsync(Product newProduct)
        {
            await _repository.AddAsync(newProduct);
            await _repository.SaveChangesAsync();

            // Recargar la entidad recién creada usando su ID, 
            // lo que fuerza a EF Core a traer el objeto Category asociado.
            var createdProductWithDetails = await _repository.GetByIdAsync(newProduct.Id);

            if (createdProductWithDetails == null)
            {
                throw new Exception("Error retrieving the created product.");
            }

            return createdProductWithDetails;
        }

        public async Task<Product?> UpdateProductAsync(Product updatedProduct)
        {
            // 1. **Verificar que el producto exista (usamos GetByIdAsync del repositorio)
            var existingProduct = await _repository.GetByIdAsync(updatedProduct.Id);

            if (existingProduct == null)
            {
                return null;
            }

            // 2. **Actualizar Propiedades (Mapeo Manual en el Servicio):**
            // En este caso, por ser UPDATE, es más seguro y explícito actualizar las propiedades 
            // una a una que depender solo del contexto para evitar actualizar campos clave (como CreatedAt).
            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.StockQuantity = updatedProduct.StockQuantity;
            existingProduct.CategoryId = updatedProduct.CategoryId;

            existingProduct.UpdatedAt = DateTime.UtcNow;

            // 3. Marcar como actualizado y guardar
            _repository.Update(existingProduct); // Marca la entidad como modificada
            await _repository.SaveChangesAsync(); // Ejecuta el UPDATE en la DB

            // 4. Recargar para obtener la Entidad Category completa (igual que en POST)
            var productWithDetails = await _repository.GetByIdAsync(existingProduct.Id);

            return productWithDetails;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var existingProduct = await _repository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return false;
            }

            _repository.Delete(existingProduct);

            var success = await _repository.SaveChangesAsync();

            return success;
        }

    }
}

