namespace StockWise.Application.DTOs.Purchase
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalCost { get; set; }

    }
}
