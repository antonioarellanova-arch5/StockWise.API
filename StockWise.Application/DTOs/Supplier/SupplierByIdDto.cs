namespace StockWise.Application.DTOs.Supplier
{
    public class SupplierByIdDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Añadimos la lista de productos asociados
        // Usamos una lista de un DTO interno o nuevo para evitar ciclos
        public List<ProductSummaryDto> Products { get; set; } = new();
    }

    // Un DTO sencillo para no repetir toda la lógica de productos aquí
    public class ProductSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}

