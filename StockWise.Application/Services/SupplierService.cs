using AutoMapper;
using StockWise.Application.DTOs.Supplier;
using StockWise.Application.Exceptions;
using StockWise.Application.Interfaces;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public SupplierService(ISupplierRepository repository, IProductRepository productRepository, IMapper mapper)
        {
            _repository = repository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync()
        {
            var supplier = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<SupplierDto>>(supplier);
        }

        public async Task<SupplierByIdDto> GetSupplierByIdAsync(int id)
        {
            var supplier = await _repository.GetByIdAsync(id);

            if (supplier == null)
            {
                throw new NotFoundException(nameof(Supplier), id);
            }

            var supplierDto = _mapper.Map<SupplierByIdDto>(supplier);

            return supplierDto;
        }

        // TODO: Eliminar este método tras verificar que el flujo basado en DTO funciona correctamente en el Front.  
       
        // Este método expone la entidad directamente y rompe el principio de encapsulamiento.

        //public async Task<Supplier> CreateSupplierAsync(Supplier newSupplier)
        //{
        //    var existingSupplier = await _repository.GetByNameAsync(newSupplier.Name);

        //    if (existingSupplier != null)
        //    {
        //        throw new ConflictException(nameof(Supplier), newSupplier.Name);
        //    }

        //    await _repository.AddAsync(newSupplier);
        //    await _repository.SaveChangesAsync();

        //    var createdSupplierWithDetails = await _repository.GetByIdAsync(newSupplier.Id);

        //    if (createdSupplierWithDetails == null)
        //    {
        //        throw new InvalidOperationException($"Failed to retrieve the created Supplier " +
        //            $"with ID {newSupplier.Id}. Data integrity error.");
        //    }

        //    return createdSupplierWithDetails;
        //}

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto) 
        {
            var existingSupplier = await _repository.GetByNameAsync(dto.Name);

            if (existingSupplier != null)
            {
                throw new ConflictException(nameof(Supplier), dto.Name);
            }

            var supplierEntity = _mapper.Map<Supplier>(dto);

            await _repository.AddAsync(supplierEntity);
            await _repository.SaveChangesAsync();

            var createdSupplierWithDetails = await _repository.GetByIdAsync(supplierEntity.Id);

            if (createdSupplierWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Supplier " +
                                                    $"with ID {supplierEntity.Id}. Data integrity error.");
            }

            var createdDto = _mapper.Map<SupplierDto>(createdSupplierWithDetails);

            return createdDto;
        }


        public async Task<SupplierDto> UpdateSupplierAsync(int id, CreateSupplierDto dto)
        {
            var existingSupplier = await _repository.GetByIdAsync(id);

            if (existingSupplier == null)
            {
                throw new NotFoundException(nameof(Supplier), id);
            }

            if (existingSupplier.Name != dto.Name)
            {
                var supplierWithNewName = await _repository.GetByNameAsync(dto.Name);

                if (supplierWithNewName != null && supplierWithNewName.Id != id)
                {
                    throw new ConflictException(nameof(Supplier), dto.Name); 
                }
            }

            _mapper.Map(dto, existingSupplier);

            existingSupplier.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingSupplier);
            await _repository.SaveChangesAsync();

            var supplierWithDetails = await _repository.GetByIdAsync(existingSupplier.Id);

            var updatedDto = _mapper.Map<SupplierDto>(supplierWithDetails);

            return updatedDto;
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

