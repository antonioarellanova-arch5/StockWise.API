using StockWise.Domain.Entities;
using StockWise.Domain.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockWise.Domain.Entities
{
    public class User : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // --- CAMPO ROLE ---
        // Usamos el Enum. EF Core lo guardará como int en la BD por defecto.
        [Required]
        public UserRole Role { get; set; } = UserRole.Employee;

    }
}

