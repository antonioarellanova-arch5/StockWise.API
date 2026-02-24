using StockWise.Application.DTOs.Supplier;

namespace StockWise.Application.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string CategoryName { get; set; }

        // Propiedad para mostrar los proveedores asociados
        public ICollection<SupplierRelationshipDto> Suppliers { get; set; } = new List<SupplierRelationshipDto>();
    }
}

