using StockWise.Domain.Entities;

namespace StockWise.Domain.Interfaces
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(int id);
        Task AddAsync(Supplier supplier);
        Task<bool> SaveChangesAsync(); 
        void Update(Supplier supplier);
        void Delete(Supplier supplier);
        Task<Supplier?> GetByNameAsync(string name);

        // LÓGICA N:M: Gestión de la relación ProductSupplier
        Task AddProductSupplierAsync(ProductSupplier productSupplier);
        void RemoveProductSupplier(ProductSupplier productSupplier);
        Task<ProductSupplier?> GetProductSupplierByIdsAsync(int productId, int supplierId);
    }
}
