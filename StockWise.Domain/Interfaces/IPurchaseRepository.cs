using StockWise.Domain.Entities;

namespace StockWise.Domain.Interfaces
{
    public interface IPurchaseRepository
    {
        Task<IEnumerable<Purchase>> GetAllAsync();

        Task<Purchase?> GetByIdWithDetailsAsync(int id);
        
        Task<bool> AddAsync(Purchase purchase);
    }
}
