using StockWise.Application.DTOs.PurchaseDetail;

namespace StockWise.Application.DTOs.Purchase
{
    public class PurchaseCreateDto
    {
        public int SupplierId { get; set; }
        public DateTime OrderDate { get; set; }

        public List<PurchaseDetailCreateDto> Details { get; set; } = new List<PurchaseDetailCreateDto>();
    }
}
