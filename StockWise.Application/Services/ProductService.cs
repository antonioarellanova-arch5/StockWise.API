using StockWise.Application.Exceptions;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categoryRepository; 

        public ProductService(IProductRepository repository, ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }
            return product;
        }

        public async Task<Product> CreateProductAsync(Product newProduct)
        {
            // VALIDACIÓN DE CLAVE FORÁNEA
            // Usamos el repositorio inyectado para validar la existencia de la Categoría.
            var existingCategory = await _categoryRepository.GetByIdAsync(newProduct.CategoryId);

            if (existingCategory == null)
            {
                throw new NotFoundException(nameof(Category), newProduct.CategoryId);
            }

            // Chequeo de Conflicto de Negocio (Nombre de producto único)
            var existingProduct = await _repository.GetByNameAsync(newProduct.Name);

            if (existingProduct != null)
            {
                // Lanzar la ConflictException si el nombre ya está en uso.
                throw new ConflictException("Product", newProduct.Name);
            }

            await _repository.AddAsync(newProduct);
            await _repository.SaveChangesAsync();

            // Recargar la entidad recién creada usando su ID, 
            // lo que fuerza a EF Core a traer el objeto Category asociado.
            var createdProductWithDetails = await _repository.GetByIdAsync(newProduct.Id);

            if (createdProductWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Product with ID {newProduct.Id}. Data integrity error.");
            }

            return createdProductWithDetails;
        }

        public async Task<Product?> UpdateProductAsync(Product updatedProduct)
        {
            // 1. **Verificar que el producto exista (usamos GetByIdAsync del repositorio)
            var existingProduct = await _repository.GetByIdAsync(updatedProduct.Id);

            if (existingProduct == null)
            {
                // Lanzar la NotFoundException en lugar de retornar null.
                // El Middleware atrapará esto y lo convertirá en un 404.
                throw new NotFoundException(nameof(Product), updatedProduct.Id);
            }

            // Chequeo de Conflicto de Negocio (Nombre de producto único)
            // Si el nombre ha cambiado Y ya existe otro producto con ese nuevo nombre
            if (existingProduct.Name != updatedProduct.Name)
            {
                var productWithNewName = await _repository.GetByNameAsync(updatedProduct.Name);

                if (productWithNewName != null)
                {
                    throw new ConflictException("Product", updatedProduct.Name);
                }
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

        public async Task DeleteProductAsync(int id) 
        {
            var existingProduct = await _repository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            _repository.Delete(existingProduct);

            await _repository.SaveChangesAsync();
        }

    }
}

