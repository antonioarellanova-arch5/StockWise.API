using StockWise.Domain.Entities;

namespace StockWise.Domain.Entities
{
    public class ProductSupplier
    {
        // Clave Foránea y parte de la Clave Primaria compuesta
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!; // Propiedad de navegación

        // Clave Foránea y parte de la Clave Primaria compuesta
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!; // Propiedad de navegación

        // Se pueden añadir propiedades específicas del join, ej. 'PriceAgreementDate'
    }
}