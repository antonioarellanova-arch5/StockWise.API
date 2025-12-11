using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El nombre no puede exceder los 200 caracteres.")]
        public required string Name { get; set; } 

        public string? Description { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad en stock no puede ser negativa.")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Debe especificar la Categoría del producto.")]
        public int CategoryId { get; set; }
    }
}



