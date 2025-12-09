namespace StockWise.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Relación con Categoría (FK)
        public int CategoryId { get; set; }

        // Propiedad de navegación
        public virtual Category Category { get; set; } = null!;
    }
}
