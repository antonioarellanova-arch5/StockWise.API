using StockWise.Application.Exceptions;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;
        private readonly IProductRepository _productRepository;

        public SupplierService(ISupplierRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Supplier> GetSupplierByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                throw new NotFoundException(nameof(Supplier), id);
            }
            return product;
        }

        public async Task<Supplier> CreateSupplierAsync(Supplier newSupplier)
        {
            var existingSupplier = await _repository.GetByNameAsync(newSupplier.Name);

            if (existingSupplier != null)
            {
                throw new ConflictException(nameof(Supplier), newSupplier.Name);
            }

            await _repository.AddAsync(newSupplier);
            await _repository.SaveChangesAsync();

            var createdSupplierWithDetails = await _repository.GetByIdAsync(newSupplier.Id);

            if (createdSupplierWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Supplier with ID {newSupplier.Id}. Data integrity error.");
            }

            return createdSupplierWithDetails;
        }

        public async Task<Supplier?> UpdateSupplierAsync(Supplier updatedSupplier)
        {
            var existingSupplier = await _repository.GetByIdAsync(updatedSupplier.Id);

            if (existingSupplier == null)
            {
                throw new NotFoundException(nameof(Supplier), updatedSupplier.Id);
            }

            if (existingSupplier.Name != updatedSupplier.Name)
            {
                var supplierWithNewName = await _repository.GetByNameAsync(updatedSupplier.Name);

                if (supplierWithNewName != null)
                {
                    throw new ConflictException(nameof(Supplier), updatedSupplier.Id);
                }
            }


            existingSupplier.Name = updatedSupplier.Name;
            existingSupplier.ContactEmail = updatedSupplier.ContactEmail;

            existingSupplier.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingSupplier); 
            await _repository.SaveChangesAsync(); 

            var supplierWithDetails = await _repository.GetByIdAsync(existingSupplier.Id);

            return supplierWithDetails;
        }

        public async Task DeleteSupplierAsync(int id)
        {
            var existingSupplier = await _repository.GetByIdAsync(id);

            if (existingSupplier == null)
            {
                throw new NotFoundException(nameof(Supplier), id);
            }

            _repository.Delete(existingSupplier);

            await _repository.SaveChangesAsync();
        }

        // ----------------------------------------
        // IMPLEMENTACIÓN LÓGICA N:M: DASOCIACIÓN
        // ----------------------------------------
        public async Task AssociateProductAsync(int supplierId, int productId)
        {
            // 1. Validar existencia del Proveedor y Producto
            var supplier = await _repository.GetByIdAsync(supplierId);
            if (supplier == null)
            {
                throw new NotFoundException(nameof(Supplier), supplierId);
            }

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                throw new NotFoundException(nameof(Product), productId);
            }

            // 2. Verificar si la asociación ya existe
            var existingAssociation = await _repository.GetProductSupplierByIdsAsync(productId, supplierId);
            if (existingAssociation != null)
            {
                return;
            }

            // 3. Crear la nueva entidad de Join
            var newAssociation = new ProductSupplier
            {
                ProductId = productId,
                SupplierId = supplierId
            };

            // 4. Registrar y Guardar cambios
            await _repository.AddProductSupplierAsync(newAssociation);
            await _repository.SaveChangesAsync();
        }


        // ----------------------------------------
        // IMPLEMENTACIÓN LÓGICA N:M: DESASOCIACIÓN
        // ----------------------------------------

        public async Task DissociateProductAsync(int supplierId, int productId)
        {
            // 1. Buscar la asociación existente
            var existingAssociation = await _repository.GetProductSupplierByIdsAsync(productId, supplierId);

            // 2. Si no existe, no hay nada que eliminar
            if (existingAssociation == null)
            {
                return;
            }

            _repository.RemoveProductSupplier(existingAssociation);
            await _repository.SaveChangesAsync();
        }

    }
}

