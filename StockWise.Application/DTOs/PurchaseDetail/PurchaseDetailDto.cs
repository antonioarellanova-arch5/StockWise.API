namespace StockWise.Application.DTOs.PurchaseDetail
{
    public class PurchaseDetailDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }
        public List<PurchaseDetailItemDto> Details { get; set; } = new();
    }

    // Líneas de la factura
    public class PurchaseDetailItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => Quantity * UnitPrice;
    }
}

