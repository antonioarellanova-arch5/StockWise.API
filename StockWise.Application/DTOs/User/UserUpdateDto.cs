using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs.User
{
    public class UserUpdateDto
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio.")]
        public string? Role { get; set; } 
        public bool IsActive { get; set; }
    }
}