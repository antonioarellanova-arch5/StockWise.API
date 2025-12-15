using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs.Supplier
{
    public class CreateSupplierDto
    {
        [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "El correo electrónico de contacto es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        public string ContactEmail { get; set; } = string.Empty;
    }
}
