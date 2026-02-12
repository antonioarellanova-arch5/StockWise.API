using StockWise.Application.DTOs.Supplier;

namespace StockWise.Application.Interfaces
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
        Task<SupplierByIdDto> GetSupplierByIdAsync(int id);
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto newSupplier);
        Task<SupplierDto> UpdateSupplierAsync(int id, CreateSupplierDto dto);
        Task DeleteSupplierAsync(int id);

        // LÓGICA N:M: Métodos de Asociación
        Task AssociateProductAsync(int supplierId, int productId);
        Task DissociateProductAsync(int supplierId, int productId);
    }
}


