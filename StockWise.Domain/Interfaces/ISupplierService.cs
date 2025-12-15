using StockWise.Domain.Entities;

namespace StockWise.Application.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync();
        Task<Supplier> GetSupplierByIdAsync(int id);
        Task<Supplier> CreateSupplierAsync(Supplier newSupplier);
        Task<Supplier?> UpdateSupplierAsync(Supplier updatedSupplier);
        Task DeleteSupplierAsync(int id);

        // LÓGICA N:M: Métodos de Asociación
        Task AssociateProductAsync(int supplierId, int productId);
        Task DissociateProductAsync(int supplierId, int productId);
    }
}


