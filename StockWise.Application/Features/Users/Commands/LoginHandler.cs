using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Application.Features.Users.Commands
{
    public class LoginHandler : IRequestHandler<LoginRequest, string>
    {
        private readonly StockWiseDbContext _context;
        private readonly IJwtGenerator _jwtGenerator;
        private readonly IPasswordHasher<User> _passwordHasher;

        public LoginHandler(StockWiseDbContext context, IJwtGenerator jwtGenerator, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _jwtGenerator = jwtGenerator;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> Handle(LoginRequest request, CancellationToken cancellationToken)
        {
            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

            if (user == null) throw new Exception("Credenciales inválidas");

            // 2. Validar PasswordHash 
            // VERIFICACIÓN DEL HASH
            // Compara el password en texto plano del request con el hash de la BD
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Credenciales inválidas");


            // 3. Generar el Token
            return _jwtGenerator.CreateToken(user); 
        }
    }
}
   