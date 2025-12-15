using StockWise.Domain.Entities;

namespace StockWise.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        // Relación con Categoría (FK)
        public int CategoryId { get; set; }

        // Propiedad de navegación
        public virtual Category Category { get; set; } = null!;

        // Propiedad de Navegación N:M (usando la entidad de Join)
        public ICollection<ProductSupplier> ProductSuppliers { get; set; } = new List<ProductSupplier>();
    }
}