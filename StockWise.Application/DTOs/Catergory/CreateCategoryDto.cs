using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs.Catergory
{
    /// <summary>
    /// Data Transfer Object para crear una nueva Categoría.
    /// </summary>
    public class CreateCategoryDto
    {
        /// <summary>
        /// Name of the new category. Must be unique.
        /// </summary>
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]

        public required string Name { get; set; }
    }
}
