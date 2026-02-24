namespace StockWise.Domain.Entities
{
    public class Supplier : BaseEntity
    {
        public required string Name { get; set; }
        public string ContactEmail { get; set; } = string.Empty;

        // Propiedad de Navegación N:M (usando la entidad de Join)
        public ICollection<ProductSupplier> ProductSuppliers { get; set; } = new List<ProductSupplier>();
    }
}
