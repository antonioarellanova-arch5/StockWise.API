namespace StockWise.Application.DTOs.Supplier
{
    public class SupplierDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
