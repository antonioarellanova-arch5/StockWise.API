using StockWise.Application.DTOs.Purchase;
using StockWise.Application.DTOs.PurchaseDetail;

namespace StockWise.Application.Interfaces
{
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseDto>> GetAllPurchasesAsync();

        Task<PurchaseDetailDto> GetPurchaseByIdAsync(int id);

        Task<bool> RegisterPurchaseAsync(PurchaseCreateDto purchaseDto);
    }
}
