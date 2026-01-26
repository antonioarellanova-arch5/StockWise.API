namespace StockWise.Application.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; } // Lo enviamos como string para el Front
        public bool IsActive { get; set; }
    }
}
