using AutoMapper;
using StockWise.Application.DTOs.Product;
using StockWise.Application.Exceptions;
using StockWise.Application.Interfaces;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, ICategoryRepository categoryRepository, IMapper mapper)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products); 
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            var productDto = _mapper.Map<ProductDto>(product);

            return productDto;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            // 1. Mapeo de ENTRADA (DTO -> Entidad) - ¡Manejado por el Servicio!
            var newProduct = _mapper.Map<Product>(dto); 

            // 2. Lógica de Negocio (Validación de Clave Foránea)
            var existingCategory = await _categoryRepository.GetByIdAsync(newProduct.CategoryId);
            if (existingCategory == null)
            {
                throw new NotFoundException(nameof(Category), newProduct.CategoryId);
            }

            // 3. Chequeo de Conflicto de Negocio (Nombre de producto único)
            var existingProduct = await _repository.GetByNameAsync(newProduct.Name);
            if (existingProduct != null)
            {
                throw new ConflictException("Product", newProduct.Name);
            }

            // 4. Persistencia
            await _repository.AddAsync(newProduct);
            await _repository.SaveChangesAsync();

            // 5. Recargar la entidad (ya tiene el ID y los detalles)
            var createdProductWithDetails = await _repository.GetByIdAsync(newProduct.Id);

            if (createdProductWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Product with ID " +
                    $"{newProduct.Id}. Data integrity error.");
            }

            // 6. Mapeo de SALIDA (Entidad -> DTO) - ¡Manejado por el Servicio!
            var createdDto = _mapper.Map<ProductDto>(createdProductWithDetails);

            return createdDto;
        }

        public async Task<ProductDto> UpdateProductAsync(int id, ProductUpdateDto dto)
        {
            // 1. **Verificar que el producto exista** (Usamos el ID del path)
            var existingProduct = await _repository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                // Lanzar la excepción para que el middleware la maneje (404)
                throw new NotFoundException(nameof(Product), id);
            }

            // 2. **Chequeo de Conflicto de Negocio (Nombre de producto único)**
            // El nombre a chequear está en el DTO, no en la entidad antigua
            if (existingProduct.Name != dto.Name) // Compara el nombre actual con el nuevo nombre en el DTO
            {
                var productWithNewName = await _repository.GetByNameAsync(dto.Name);

                // Verifica que la entidad con el nuevo nombre exista y NO sea la entidad que estamos actualizando
                if (productWithNewName != null && productWithNewName.Id != id)
                {
                    throw new ConflictException("Product", dto.Name);
                }

            }

            var existingCategory = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (existingCategory == null)
            {
                // El test ahora espera esta excepción si la categoría no existe
                throw new NotFoundException(nameof(Category), dto.CategoryId);
            }

            // 3. **Mapeo DTO -> Entidad Existente (Actualización Limpia)**
            // AutoMapper puede actualizar una entidad existente a partir de un DTO.
            // Esto es mucho más limpio que la asignación manual.
            _mapper.Map(dto, existingProduct);

            // 4. Actualizar campos de control y guardar
            existingProduct.Name = dto.Name;
            existingProduct.Description = dto.Description;
            existingProduct.Price = dto.Price;
            existingProduct.StockQuantity = dto.StockQuantity;
            existingProduct.CategoryId = dto.CategoryId;

            existingProduct.UpdatedAt = DateTime.UtcNow;

            // 5. Marcar como actualizado y guardar
            // Nota: Si usas EF Core, a veces solo se necesita SaveChangesAsync() si la entidad fue traída y modificada.
            _repository.Update(existingProduct); // Asegura que el estado sea Modified
            await _repository.SaveChangesAsync();

            // 6. Recargar para obtener los detalles completos (Categoría, etc.)
            var productWithDetails = await _repository.GetByIdAsync(existingProduct.Id);

            // 7. Mapeo de SALIDA (Entidad -> DTO)
            var updatedDto = _mapper.Map<ProductDto>(productWithDetails);

            return updatedDto;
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

        public async Task<IEnumerable<ProductAutocompleteDto>> GetProductsBySupplierAsync(int supplierId)
        {
            var products = await _repository.GetBySupplierIdAsync(supplierId);

            return _mapper.Map<IEnumerable<ProductAutocompleteDto>>(products);
        }


    }
}

