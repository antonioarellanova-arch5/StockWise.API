using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs.Product
{
    public class ProductUpdateDto
    {
        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El nombre no puede exceder los 200 caracteres.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the descriptive text associated with the object.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the price of the item.
        /// </summary>
        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the number of units available in stock for the item.
        /// </summary>
        [Required(ErrorMessage = "La cantidad en stock es obligatoria.")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad en stock no puede ser negativa.")]
        public int StockQuantity { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the category to which the product belongs.
        /// </summary>
        [Required(ErrorMessage = "Debe especificar la Categoría del producto.")]
        public int CategoryId { get; set; }
    }
}








