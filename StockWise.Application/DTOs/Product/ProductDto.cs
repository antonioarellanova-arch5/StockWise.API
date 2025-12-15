using StockWise.Application.DTOs.Supplier;

namespace StockWise.Application.DTOs.Product
{
    public class ProductDto
    {
        /// <summary>
        /// Unique identifier of the product. It is auto-generated upon creation.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Descriptive name of the product. Must be unique in the database.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Detailed description of the product.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The unit price of the product. Must be a positive value.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Quantity of units available in inventory.
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Name of the category to which the product belongs.
        /// </summary>
        public string CategoryName { get; set; }

        // Propiedad para mostrar los proveedores asociados
        public ICollection<SupplierRelationshipDto> Suppliers { get; set; } = new List<SupplierRelationshipDto>();
    }
}

