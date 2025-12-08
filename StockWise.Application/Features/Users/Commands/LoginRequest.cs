using MediatR;

namespace StockWise.Application.Features.Users.Commands
{
    // Definimos que este comando devuelve un string (el JWT)
    public class LoginRequest : IRequest<string>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
