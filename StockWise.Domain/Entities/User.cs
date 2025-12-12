using StockWise.Domain.Entities.Enums;

namespace StockWise.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        // --- EL CAMPO ROLE ---
        // Usamos el Enum. EF Core lo guardará como int en la BD por defecto.
        public UserRole Role { get; set; } = UserRole.Employee;

    }
}